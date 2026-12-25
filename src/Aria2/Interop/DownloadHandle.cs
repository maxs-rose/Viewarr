using System.Runtime.InteropServices;

namespace Aria2.Interop;

/// <summary>
///     A short-lived view of one download's state. Dispose it before returning control to the
///     aria2 event loop, since aria2 may free the download it points at.
/// </summary>
internal readonly unsafe ref struct DownloadHandle(nint handle) : IDisposable
{
    public static DownloadHandle Open(nint session, ulong gid) => new(NativeMethods.GetDownloadHandle(session, gid));

    public bool IsValid => handle != 0;

    public DownloadProgress GetProgress() => new(
        CompletedLength: NativeMethods.DownloadHandleGetCompletedLength(handle),
        TotalLength: NativeMethods.DownloadHandleGetTotalLength(handle),
        DownloadSpeedBytesPerSec: NativeMethods.DownloadHandleGetDownloadSpeed(handle),
        Connections: NativeMethods.DownloadHandleGetConnections(handle));

    public DownloadStatus GetStatus() => (DownloadStatus)NativeMethods.DownloadHandleGetStatus(handle);

    public NativeErrorCode GetErrorCode() => (NativeErrorCode)NativeMethods.DownloadHandleGetErrorCode(handle);

    public string GetDirectory() => TakeString(NativeMethods.DownloadHandleGetDir(handle)) ?? "";

    public DownloadInfo GetInfo(Guid id)
    {
        var status = GetStatus();
        var stopped = status is DownloadStatus.Complete or DownloadStatus.Error or DownloadStatus.Removed;

        return new DownloadInfo(
            id,
            status,
            NativeMethods.DownloadHandleGetTotalLength(handle),
            NativeMethods.DownloadHandleGetCompletedLength(handle),
            NativeMethods.DownloadHandleGetUploadLength(handle),
            NativeMethods.DownloadHandleGetDownloadSpeed(handle),
            NativeMethods.DownloadHandleGetUploadSpeed(handle),
            NativeMethods.DownloadHandleGetConnections(handle),
            NativeMethods.DownloadHandleGetPieceLength(handle),
            NativeMethods.DownloadHandleGetNumPieces(handle),
            TakeString(NativeMethods.DownloadHandleGetBitfieldHex(handle)),
            stopped ? NativeMethods.DownloadHandleGetErrorCode(handle) : null,
            GetDirectory(),
            GetFiles(),
            GetTorrent());
    }

    private DownloadFile[] GetFiles()
    {
        var count = NativeMethods.DownloadHandleGetFiles(handle, out var files);
        if (files == 0)
            return [];

        try
        {
            var result = new DownloadFile[count];
            for (var i = 0; i < count; i++)
            {
                ref readonly var file = ref ((NativeFileData*)files)[i];

                var uris = new DownloadFileUri[file.UrisCount];
                for (var j = 0; j < uris.Length; j++)
                {
                    ref readonly var uri = ref ((NativeUriData*)file.Uris)[j];
                    uris[j] = new DownloadFileUri(Marshal.PtrToStringUTF8(uri.Uri) ?? "", uri.Status == UriStatus.Used);
                }

                result[i] = new DownloadFile(
                    file.Index, Marshal.PtrToStringUTF8(file.Path) ?? "", file.Length, file.CompletedLength, file.Selected != 0, uris);
            }

            return result;
        }
        finally
        {
            NativeMethods.FreeFileDataArray(files, count);
        }
    }

    /// <summary>Only has the info hash once the download has stopped.</summary>
    public TorrentInfo? GetTorrent()
    {
        if (TakeString(NativeMethods.DownloadHandleGetInfoHashHex(handle)) is not { } infoHash)
            return null;

        NativeMethods.DownloadHandleGetBtMetaInfo(handle, out var info);
        try
        {
            var tiers = new string[info.TierCount][];
            var next = 0;
            for (var i = 0; i < tiers.Length; i++)
            {
                tiers[i] = new string[((int*)info.TierSizes)[i]];
                for (var j = 0; j < tiers[i].Length; j++)
                    tiers[i][j] = Marshal.PtrToStringUTF8(((nint*)info.AnnounceUris)[next++]) ?? "";
            }

            return new TorrentInfo(
                infoHash,
                NullIfEmpty(Marshal.PtrToStringUTF8(info.Name)),
                (TorrentFileMode)info.Mode,
                NullIfEmpty(Marshal.PtrToStringUTF8(info.Comment)),
                ToDate(info.CreationDate),
                tiers);
        }
        finally
        {
            NativeMethods.FreeBtMetaInfoData(ref info);
        }
    }

    // The date comes from the torrent, so it can be anything.
    private static DateTimeOffset? ToDate(long unixSeconds) =>
        unixSeconds > 0 && unixSeconds <= DateTimeOffset.MaxValue.ToUnixTimeSeconds()
            ? DateTimeOffset.FromUnixTimeSeconds(unixSeconds)
            : null;

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    /// <summary>Copies and releases a native string, treating an empty one as missing.</summary>
    private static string? TakeString(nint value)
    {
        try
        {
            return NullIfEmpty(Marshal.PtrToStringUTF8(value));
        }
        finally
        {
            NativeMethods.FreeString(value);
        }
    }

    /// <summary>The paths of the files in the download, except those aria2 has not named yet.</summary>
    public string[] GetFilePaths()
    {
        var count = NativeMethods.DownloadHandleGetFiles(handle, out var files);
        if (files == 0)
            return [];

        try
        {
            var paths = new List<string>();
            foreach (var file in new ReadOnlySpan<NativeFileData>((void*)files, count))
                if (Marshal.PtrToStringUTF8(file.Path) is { Length: > 0 } path)
                    paths.Add(path);
            return [..paths];
        }
        finally
        {
            NativeMethods.FreeFileDataArray(files, count);
        }
    }

    /// <summary>The GIDs of downloads this one spawned, e.g. a magnet link's content download.</summary>
    public ulong[] GetFollowedBy()
    {
        var count = NativeMethods.DownloadHandleGetFollowedBy(handle, out var gids);
        if (gids == 0)
            return [];

        try
        {
            return new ReadOnlySpan<ulong>((void*)gids, count).ToArray();
        }
        finally
        {
            NativeMethods.FreeGidArray(gids);
        }
    }

    public void Dispose()
    {
        if (IsValid)
            NativeMethods.DeleteDownloadHandle(handle);
    }
}
