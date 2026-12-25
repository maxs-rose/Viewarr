using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Aria2.Interop;
using Microsoft.Extensions.Logging;

namespace Aria2;

/// <summary>
///     An in-process aria2 download engine.
/// </summary>
/// <remarks>
///     aria2 is single-threaded, so every native call happens on one dedicated engine thread.
///     Public methods enqueue work for that thread and return a task that completes when aria2
///     reports the download finished.
/// </remarks>
public sealed unsafe class Aria2Lib : IDisposable
{
    private static readonly TimeSpan ProgressInterval = TimeSpan.FromMilliseconds(10);

    private static readonly string[] DefaultPublicTrackers =
    [
        "udp://tracker.opentrackr.org:1337/announce",
        "udp://open.stealth.si:80/announce",
        "udp://tracker.torrent.eu.org:451/announce",
        "udp://exodus.desync.com:6969/announce",
        "udp://tracker.theoks.net:6969/announce",
        "https://tracker.gbitt.info:443/announce"
    ];

    private static readonly string[] DhtBootstrapNodes =
    [
        "dht.libtorrent.org:25401",
        "dht.transmissionbt.com:6881",
        "router.bittorrent.com:6881"
    ];

    // The other nodes don't answer over IPv6.
    private static readonly string[] DhtBootstrapNodes6 = ["dht.libtorrent.org:25401"];

    public static readonly string Version = "1.37.0";

    public static readonly ImmutableArray<string> Features =
    [
        "BitTorrent",
        "HTTPS",
        "Message Digest",
        "XML-RPC"
    ];

    private readonly Dictionary<ulong, PendingDownload> _downloads = [];

    // Every download aria2 has accepted, including finished ones, so that their files can still be deleted.
    private readonly Dictionary<Guid, PendingDownload> _downloadsById = [];
    private readonly Thread _engineThread;
    private readonly HashSet<string> _excludedExtensions;
    private readonly ILogger? _logger;
    private readonly List<(PendingDownload Download, TaskCompletionSource<bool> Completion)> _pendingDeletes = [];
    private readonly Queue<Action> _pendingWork = new();

    private readonly (string Key, string Value)[] _sessionOptions;
    private readonly TaskCompletionSource _sessionStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);

    // _pendingWork and _engineStopped are guarded by _workLock; everything else below is engine-thread only.
    private readonly Lock _workLock = new();
    private int _disposed;
    private bool _engineStopped;
    private GCHandle<Aria2Lib> _selfHandle;
    private nint _session;

    /// <param name="dhtStateDirectory">Where to persist the DHT routing table. Defaults to %LOCALAPPDATA%\Aria2.</param>
    /// <param name="listenPort">The TCP and DHT (UDP) port for BitTorrent. aria2 picks one if omitted.</param>
    /// <param name="logger">
    ///     Receives aria2's log messages, from the lowest level it has enabled when this instance is created.
    ///     Called on the engine thread.
    /// </param>
    /// <param name="excludedExtensions">
    ///     Extensions, such as ".exe", of files to leave out of torrents, including those of magnet links. A torrent
    ///     with no other files ends with <see cref="DownloadStatus.Error" />. Does not affect other downloads.
    /// </param>
    public Aria2Lib(
        string? dhtStateDirectory = null,
        int? listenPort = null,
        ILogger? logger = null,
        IEnumerable<string>? excludedExtensions = null)
    {
        _logger = logger;
        _excludedExtensions = [with(StringComparer.OrdinalIgnoreCase), ..excludedExtensions ?? []];

        dhtStateDirectory ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Aria2");
        Directory.CreateDirectory(dhtStateDirectory);

        _sessionOptions = [..GetSessionOptions(dhtStateDirectory, listenPort)];

        if (NativeMethods.LibraryInit() is var initResult and not 0)
            throw new InvalidOperationException($"aria2 library initialization failed with code {initResult}.");

        _selfHandle = new GCHandle<Aria2Lib>(this);
        _engineThread = new Thread(RunEngine) { IsBackground = true, Name = "aria2 engine" };
        // Not Start, which would leave the engine in the trace of whichever caller happened to create this instance.
        _engineThread.UnsafeStart();

        try
        {
            _sessionStarted.Task.GetAwaiter().GetResult();
        }
        catch
        {
            _engineThread.Join();
            _selfHandle.Dispose();
            NativeMethods.LibraryDeinit();
            throw;
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 1)
            return;

        TryPost(() => NativeMethods.Shutdown(_session, 1));
        _engineThread.Join();

        _selfHandle.Dispose();
        NativeMethods.LibraryDeinit();
    }

    public Task<DownloadStatus> DownloadAsync(
        string uri,
        string downloadDirectory,
        Guid downloadId,
        IProgress<DownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uri);
        return AddUriAsync(uri, downloadDirectory, [], progress, downloadId, cancellationToken);
    }

    public Task<DownloadStatus> AddMagnetAsync(
        string magnetUri,
        string downloadDirectory,
        Guid downloadId,
        IEnumerable<string>? trackers = null,
        IProgress<DownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(magnetUri);
        if (!magnetUri.StartsWith("magnet:", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Expected a magnet URI starting with \"magnet:\".", nameof(magnetUri));

        return AddUriAsync(magnetUri, downloadDirectory, trackers ?? DefaultPublicTrackers, progress, downloadId, cancellationToken);
    }

    public Task<DownloadStatus> AddTorrentAsync(
        byte[] torrent,
        string downloadDirectory,
        Guid downloadId,
        IProgress<DownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(torrent);
        if (torrent.Length == 0)
            throw new ArgumentException("The torrent is empty.", nameof(torrent));

        return AddAsync((download, options) => StartTorrent(download, torrent, options), downloadDirectory, [], progress, downloadId, cancellationToken);
    }

    public void CancelDownload(Guid downloadId)
    {
        TryPost(() =>
        {
            foreach (var download in _downloads.Values.Where(d => d.Id == downloadId).ToArray())
                Cancel(download, CancellationToken.None);
        });
    }

    public Task<DownloadInfo?> TellStatusAsync(Guid downloadId)
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);

        var completion = new TaskCompletionSource<DownloadInfo?>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!TryPost(() => TellStatus(downloadId, completion)))
            throw new ObjectDisposedException(GetType().FullName);

        return completion.Task;
    }

    /// <summary>Counts the known DHT nodes. There are none until the first torrent or magnet link starts the DHT.</summary>
    public Task<DhtNodeCount> GetDhtNodeCountAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);

        var completion = new TaskCompletionSource<DhtNodeCount>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!TryPost(() => GetDhtNodeCount(completion)))
            throw new ObjectDisposedException(GetType().FullName);

        return completion.Task;
    }

    public void RemoveDownloadResult(Guid downloadId)
    {
        TryPost(() =>
        {
            if (!_downloadsById.TryGetValue(downloadId, out var download))
                return;

            Cancel(download, CancellationToken.None);
            Forget(download);
        });
    }

    public Task<bool> DeleteDownloadAsync(Guid downloadId)
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);

        var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!TryPost(() => StartDelete(downloadId, completion)))
            throw new ObjectDisposedException(GetType().FullName);

        return completion.Task;
    }

    private Task<DownloadStatus> AddUriAsync(
        string uri,
        string downloadDirectory,
        IEnumerable<string> trackers,
        IProgress<DownloadProgress>? progress,
        Guid downloadId,
        CancellationToken cancellationToken)
    {
        return AddAsync((download, options) => StartUri(download, uri, options), downloadDirectory, trackers, progress, downloadId, cancellationToken);
    }

    private Task<DownloadStatus> AddAsync(
        Action<PendingDownload, List<(string Key, string Value)>> start,
        string downloadDirectory,
        IEnumerable<string> trackers,
        IProgress<DownloadProgress>? progress,
        Guid downloadId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(downloadDirectory);
        ObjectDisposedException.ThrowIf(_disposed != 0, this);

        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<DownloadStatus>(cancellationToken);

        List<(string Key, string Value)> options = [("dir", downloadDirectory)];
        if (string.Join(',', trackers.Where(t => !string.IsNullOrWhiteSpace(t))) is { Length: > 0 } trackerList)
            options.Add(("bt-tracker", trackerList));

        var download = new PendingDownload(downloadId, progress);
        download.CancellationRegistration = cancellationToken.Register(() => TryPost(() => Cancel(download, cancellationToken)));

        if (!TryPost(() => start(download, options)))
            throw new ObjectDisposedException(GetType().FullName);

        return download.Task;
    }


    private void RunEngine()
    {
        try
        {
            if (_logger is not null)
                NativeMethods.SetLogCallback(&OnLogMessage, GCHandle<Aria2Lib>.ToIntPtr(_selfHandle));

            using var options = new NativeOptions(_sessionOptions);
            _session = NativeMethods.SessionNew(
                options.Items, options.Items.Length,
                1, 0,
                &OnDownloadEvent, GCHandle<Aria2Lib>.ToIntPtr(_selfHandle));

            if (_session == 0)
                throw new InvalidOperationException("aria2 failed to create a session.");
        }
        catch (Exception ex)
        {
            _sessionStarted.SetException(ex);
            return;
        }

        _sessionStarted.SetResult();

        do
        {
            RunPendingWork();
            RunPendingDeletes();
            ReportProgress();
        } while (NativeMethods.Run(_session, RunMode.Once) == 1);

        lock (_workLock)
        {
            _engineStopped = true;
        }

        RunPendingWork();
        RunPendingDeletes();

        var disposed = new ObjectDisposedException(GetType().FullName, "The download engine stopped before the download finished.");
        foreach (var download in _downloads.Values)
            download.Fail(disposed);
        _downloads.Clear();

        foreach (var (_, completion) in _pendingDeletes)
            completion.SetException(disposed);
        _pendingDeletes.Clear();

        NativeMethods.SessionFinal(_session);
    }

    private bool TryPost(Action work)
    {
        lock (_workLock)
        {
            if (_engineStopped)
                return false;

            _pendingWork.Enqueue(work);
            return true;
        }
    }

    private void RunPendingWork()
    {
        while (true)
        {
            Action? work;
            lock (_workLock)
            {
                if (!_pendingWork.TryDequeue(out work))
                    return;
            }

            work();
        }
    }

    private void StartUri(PendingDownload download, string uri, List<(string Key, string Value)> options)
    {
        if (download.Task.IsCompleted)
            return;

        using var nativeOptions = new NativeOptions(options);
        var result = NativeMethods.AddUri(_session, out var gid, [uri], 1, nativeOptions.Items, nativeOptions.Items.Length, -1);
        if (result != 0)
        {
            download.Fail(new InvalidOperationException($"aria2 rejected '{uri}' with code {result}."));
            return;
        }

        Track(download, gid);
    }

    private void StartTorrent(PendingDownload download, byte[] torrent, List<(string Key, string Value)> options)
    {
        if (download.Task.IsCompleted)
            return;

        string? torrentFile = null;
        try
        {
            torrentFile = Path.GetTempFileName();
            File.WriteAllBytes(torrentFile, torrent);

            using var nativeOptions = new NativeOptions(options);
            var result = NativeMethods.AddTorrent(
                _session, out var gid, torrentFile, [], 0, nativeOptions.Items, nativeOptions.Items.Length, -1);

            if (result != 0)
                download.Fail(new InvalidOperationException($"aria2 rejected the torrent with code {result}."));
            else
                Track(download, gid);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            download.Fail(ex);
        }
        finally
        {
            DeleteTemporaryFile(torrentFile);
        }
    }

    private void DeleteTemporaryFile(string? path)
    {
        try
        {
            if (path is not null)
                File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger?.LogWarning(ex, "Could not delete the temporary file {Path}", path);
        }
    }

    private void Track(PendingDownload download, ulong gid)
    {
        download.Gid = gid;
        _downloads[gid] = download;
        _downloadsById[download.Id] = download;
        RememberTorrent(download);
        ExcludeFiles(download);
    }

    private void ExcludeFiles(PendingDownload download)
    {
        if (_excludedExtensions.Count == 0 || download.Torrent is null or { Mode: TorrentFileMode.None })
            return;

        DownloadInfo info;
        using (var handle = DownloadHandle.Open(_session, download.Gid))
        {
            if (!handle.IsValid)
                return;
            info = handle.GetInfo(download.Id);
        }

        var wanted = info.Files.Where(f => !IsExcluded(f.Path)).ToArray();
        if (wanted.Length == info.Files.Count)
            return;

        if (wanted.Length > 0)
        {
            using var options = new NativeOptions([("select-file", string.Join(',', wanted.Select(f => f.Index)))]);
            if (NativeMethods.ChangeOption(_session, download.Gid, options.Items, options.Items.Length) == 0)
            {
                _logger?.LogInformation(
                    "Excluded {Count} unwanted files from {Torrent}", info.Files.Count - wanted.Length, download.Torrent.Name);
                return;
            }
        }

        _logger?.LogWarning("Rejected {Torrent}, as its unwanted files could not be left out or are all it has", download.Torrent.Name);

        download.Rejected = info with { Status = DownloadStatus.Error, ErrorCode = 1 };
        NativeMethods.RemoveDownload(_session, download.Gid, 1);
        Finish(download, DownloadStatus.Error);
    }

    private bool IsExcluded(string path)
    {
        return _excludedExtensions.Contains(Path.GetExtension(path.TrimEnd('.', ' ')));
    }

    private void RememberTorrent(PendingDownload download)
    {
        using var handle = DownloadHandle.Open(_session, download.Gid);
        if (handle.IsValid)
            download.Torrent = handle.GetTorrent();
    }

    private void Cancel(PendingDownload download, CancellationToken cancellationToken)
    {
        if (!download.TryCancel(cancellationToken))
            return;

        if (_downloads.Remove(download.Gid))
            NativeMethods.RemoveDownload(_session, download.Gid, 1);
    }

    private void TellStatus(Guid downloadId, TaskCompletionSource<DownloadInfo?> completion)
    {
        try
        {
            if (!_downloadsById.TryGetValue(downloadId, out var download))
            {
                completion.SetResult(null);
                return;
            }

            using var handle = DownloadHandle.Open(_session, download.Gid);
            var info = handle.IsValid ? handle.GetInfo(downloadId) : download.Rejected;

            // Only set once it has stopped.
            if (info is { ErrorCode: not null, Torrent: not null })
                info = info with { Torrent = download.Torrent ?? info.Torrent };

            completion.SetResult(info);
        }
        catch (Exception ex)
        {
            completion.SetException(ex);
        }
    }

    private static void GetDhtNodeCount(TaskCompletionSource<DhtNodeCount> completion)
    {
        try
        {
            if (NativeMethods.GetDhtNodeCount(out var ipv4, out var ipv6) != 0)
                throw new InvalidOperationException("aria2 failed to count the DHT nodes.");

            completion.SetResult(new DhtNodeCount(ipv4, ipv6));
        }
        catch (Exception ex)
        {
            completion.SetException(ex);
        }
    }

    private void StartDelete(Guid downloadId, TaskCompletionSource<bool> completion)
    {
        if (!_downloadsById.TryGetValue(downloadId, out var download))
        {
            completion.SetResult(false);
            return;
        }

        Cancel(download, CancellationToken.None);

        NativeMethods.RemoveDownload(_session, download.Gid, 1);

        _pendingDeletes.Add((download, completion));
    }

    private void RunPendingDeletes()
    {
        for (var i = _pendingDeletes.Count - 1; i >= 0; i--)
        {
            var (download, completion) = _pendingDeletes[i];

            using var handle = DownloadHandle.Open(_session, download.Gid);
            if (handle.IsValid && handle.GetStatus() is DownloadStatus.Active or DownloadStatus.Waiting or DownloadStatus.Paused)
                continue;

            _pendingDeletes.RemoveAt(i);
            try
            {
                var (directory, files) = GetOwnedFiles(download, handle);

                Task.Run(() => DeleteFiles(download, directory, files, completion));
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        }
    }

    private (string Directory, string[] Files) GetOwnedFiles(PendingDownload download, DownloadHandle handle)
    {
        if (download.StartedAt == 0)
            return ("", []);

        if (!handle.IsValid)
            throw new InvalidOperationException("aria2 no longer knows which files belong to the download.");

        // These mean the files belong to something else.
        if (handle.GetErrorCode() is NativeErrorCode.DuplicateDownload or NativeErrorCode.DuplicateInfoHash
            or NativeErrorCode.FileAlreadyExists or NativeErrorCode.FileRenamingFailed)
            return ("", []);

        var files = handle.GetFilePaths().ToHashSet();

        // If the files were moved away, a later download may have reused their paths.
        foreach (var other in _downloadsById.Values)
        {
            if (other.StartedAt <= download.StartedAt)
                continue;

            using var otherHandle = DownloadHandle.Open(_session, other.Gid);
            if (otherHandle.IsValid)
                files.ExceptWith(otherHandle.GetFilePaths());
        }

        return (handle.GetDirectory(), [..files]);
    }

    // Runs on the thread pool.
    private void DeleteFiles(PendingDownload download, string directory, string[] files, TaskCompletionSource<bool> completion)
    {
        try
        {
            DownloadFiles.Delete(directory, files);
            TryPost(() => Forget(download));
            completion.SetResult(true);
        }
        catch (Exception ex)
        {
            completion.SetException(ex);
        }
    }

    private void Forget(PendingDownload download)
    {
        // The ID may have been reused since.
        if (_downloadsById.TryGetValue(download.Id, out var current) && current == download)
            _downloadsById.Remove(download.Id);
    }

    private void ReportProgress()
    {
        foreach (var download in _downloads.Values)
        {
            if (download.Progress is not { } progress || Stopwatch.GetElapsedTime(download.LastProgressReport) < ProgressInterval)
                continue;

            download.LastProgressReport = Stopwatch.GetTimestamp();

            using var handle = DownloadHandle.Open(_session, download.Gid);
            if (handle.IsValid)
                Report(progress, handle.GetProgress(), download.CallerContext);
        }
    }

    // Reports in the context the download was requested in, so that the callback sees its Activity.Current.
    private static void Report(IProgress<DownloadProgress> progress, DownloadProgress value, ExecutionContext? callerContext)
    {
        if (callerContext is null)
            progress.Report(value);
        else
            ExecutionContext.Run(callerContext, _ => progress.Report(value), null);
    }

    [UnmanagedCallersOnly]
    private static int OnDownloadEvent(nint session, DownloadEvent downloadEvent, ulong gid, nint userData)
    {
        GCHandle<Aria2Lib>.FromIntPtr(userData).Target.HandleDownloadEvent(downloadEvent, gid);
        return 0;
    }

    [UnmanagedCallersOnly]
    private static void OnLogMessage(NativeLogLevel nativeLevel, nint sourceFile, int line, nint message, nint trace, nint userData)
    {
        try
        {
            var logger = GCHandle<Aria2Lib>.FromIntPtr(userData).Target._logger;
            var level = ToLogLevel(nativeLevel);
            if (logger is null || !logger.IsEnabled(level))
                return;

            var messageText = Marshal.PtrToStringUTF8(message);
            var sourceFileName = Marshal.PtrToStringUTF8(sourceFile);

            // The trace is only present if aria2 logged an exception.
            if (Marshal.PtrToStringUTF8(trace)?.TrimEnd() is { Length: > 0 } traceText)
                logger.Log(level, "[{SourceFile}:{Line}] {Message}\n{Trace}", sourceFileName, line, messageText, traceText);
            else
                logger.Log(level, "[{SourceFile}:{Line}] {Message}", sourceFileName, line, messageText);
        }
        catch
        {
            // Exceptions must not unwind into native code.
        }
    }

    // aria2's info is closer to .NET's Debug: its default level is notice.
    private static LogLevel ToLogLevel(NativeLogLevel level)
    {
        return level switch
        {
            NativeLogLevel.Debug => LogLevel.Trace,
            NativeLogLevel.Info => LogLevel.Debug,
            NativeLogLevel.Notice => LogLevel.Information,
            NativeLogLevel.Warn => LogLevel.Warning,
            _ => LogLevel.Error
        };
    }

    private void HandleDownloadEvent(DownloadEvent downloadEvent, ulong gid)
    {
        if (!_downloads.TryGetValue(gid, out var download))
            return;

        try
        {
            switch (downloadEvent)
            {
                case DownloadEvent.Start:
                    download.StartedAt = Stopwatch.GetTimestamp();
                    // For a magnet link, the content download is the first to know more than the info hash.
                    RememberTorrent(download);
                    break;

                // A magnet link downloads in two stages: first the torrent metadata, as a download of
                // its own, then the content under a new GID linked via "followed by". Keep tracking
                // the same task across the hand-over rather than completing it early.
                case DownloadEvent.Complete when FollowedBy(gid) is [var contentGid]:
                    _downloads.Remove(gid);
                    _downloads[contentGid] = download;
                    download.Gid = contentGid;
                    // The metadata was only held in memory, and the content has not started yet.
                    download.StartedAt = 0;
                    RememberTorrent(download);
                    ExcludeFiles(download);
                    break;

                // BtComplete fires once a torrent's content is downloaded, before aria2 stops it.
                case DownloadEvent.Complete or DownloadEvent.BtComplete:
                    Finish(download, DownloadStatus.Complete);
                    break;

                case DownloadEvent.Error:
                    Finish(download, DownloadStatus.Error);
                    break;

                case DownloadEvent.Stop:
                    Finish(download, DownloadStatus.Removed);
                    break;
            }
        }
        catch (Exception ex)
        {
            // Exceptions must not unwind into native code.
            _downloads.Remove(download.Gid);
            download.Fail(ex);
        }
    }

    private ulong[] FollowedBy(ulong gid)
    {
        using var handle = DownloadHandle.Open(_session, gid);
        return handle.IsValid ? handle.GetFollowedBy() : [];
    }

    private void Finish(PendingDownload download, DownloadStatus status)
    {
        _downloads.Remove(download.Gid);
        download.Complete(status);
    }

    private static IEnumerable<(string Key, string Value)> GetSessionOptions(string dhtStateDirectory, int? listenPort)
    {
        yield return ("dht-file-path", Path.Combine(dhtStateDirectory, "dht.dat"));
        yield return ("dht-file-path6", Path.Combine(dhtStateDirectory, "dht6.dat"));
        yield return ("enable-dht6", "true");
        // Multiple nodes are supported by Native/src/DHTSetup.cpp, not aria2 itself.
        yield return ("dht-entry-point", string.Join('/', DhtBootstrapNodes));
        yield return ("dht-entry-point6", string.Join('/', DhtBootstrapNodes6));

        yield return ("seed-time", "0");
        yield return ("bt-max-peers", "200");
        // Pieces can span files, so parts of files that were not selected still get written.
        yield return ("bt-remove-unselected-file", "true");
        yield return ("log-level", nameof(NativeLogLevel.Debug).ToLowerInvariant());

        if (listenPort is { } port)
        {
            yield return ("listen-port", port.ToString());
            yield return ("dht-listen-port", port.ToString());
        }
    }

    /// <summary>A download a caller is awaiting, tracked under the GID aria2 currently uses for it.</summary>
    private sealed class PendingDownload(Guid id, IProgress<DownloadProgress>? progress)
    {
        private readonly TaskCompletionSource<DownloadStatus> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<DownloadStatus> Task => _completion.Task;
        public Guid Id => id;
        public IProgress<DownloadProgress>? Progress { get; private set; } = progress;

        /// <summary>The context of the caller that requested the download, unless it suppressed its flow.</summary>
        public ExecutionContext? CallerContext { get; private set; } = ExecutionContext.Capture();

        public ulong Gid { get; set; }

        /// <summary>What was last known of the torrent, or null if this is not one.</summary>
        public TorrentInfo? Torrent { get; set; }

        /// <summary>The final state, if it was rejected for only having unwanted files.</summary>
        public DownloadInfo? Rejected { get; set; }

        /// <summary>When aria2 started on the current GID, or 0 if it has not.</summary>
        public long StartedAt { get; set; }

        public long LastProgressReport { get; set; } = Stopwatch.GetTimestamp();
        public CancellationTokenRegistration CancellationRegistration { get; set; }

        public void Complete(DownloadStatus status)
        {
            Settle(_completion.TrySetResult(status));
        }

        public void Fail(Exception exception)
        {
            Settle(_completion.TrySetException(exception));
        }

        public bool TryCancel(CancellationToken cancellationToken)
        {
            return Settle(_completion.TrySetCanceled(cancellationToken));
        }

        private bool Settle(bool settled)
        {
            if (settled)
            {
                CancellationRegistration.Dispose();

                // Finished downloads stay in _downloadsById, which should not keep the caller's state alive.
                Progress = null;
                CallerContext = null;
            }

            return settled;
        }
    }
}