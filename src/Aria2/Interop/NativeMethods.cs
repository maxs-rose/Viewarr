using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Aria2.Interop;

/// <summary>
///     Source-generated bindings for the C exports in Native/src/aria2.cpp and Logger.cpp.
///     Returned strings are copied and released by <see cref="NativeStringMarshaller" />. Other allocations are
///     returned as <see cref="nint" /> and must be released with the matching Free* function.
/// </summary>
/// <remarks>
///     The native library is built for the host architecture, which is 64-bit, where cdecl is the
///     only calling convention, so none is specified here.
/// </remarks>
internal static unsafe partial class NativeMethods
{
    private const string LibraryName = "aria2lib";

    // Library and session lifetime

    [LibraryImport(LibraryName)]
    public static partial int LibraryInit();

    [LibraryImport(LibraryName)]
    public static partial int LibraryDeinit();

    [LibraryImport(LibraryName)]
    public static partial nint SessionNew(
        Aria2Option[] options, int optionsCount,
        int keepRunning, int useSignalHandler,
        delegate* unmanaged<nint, DownloadEvent, ulong, nint, int> callback, nint userData);

    [LibraryImport(LibraryName)]
    public static partial int SessionFinal(nint session);

    [LibraryImport(LibraryName)]
    public static partial int Run(nint session, RunMode mode);

    [LibraryImport(LibraryName)]
    public static partial int Shutdown(nint session, int force);

    // Logging

    /// <summary>
    ///     Sets the callback (level, source file, line, message, trace, user data) for messages logged
    ///     on the calling thread. Its strings are only valid during the call.
    /// </summary>
    [LibraryImport(LibraryName)]
    public static partial void SetLogCallback(
        delegate* unmanaged<NativeLogLevel, nint, int, nint, nint, nint, void> callback, nint userData);

    // GIDs

    [LibraryImport(LibraryName)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? GidToHex(ulong gid);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    public static partial ulong HexToGid(string hex);

    [LibraryImport(LibraryName)]
    public static partial int IsNull(ulong gid);

    // Adding and controlling downloads

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int AddUri(
        nint session, out ulong gid,
        string[] uris, int urisCount,
        Aria2Option[] options, int optionsCount,
        int position);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int AddMetalink(
        nint session, out nint gids, out int gidsCount,
        string metalinkFile,
        Aria2Option[] options, int optionsCount,
        int position);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int AddTorrent(
        nint session, out ulong gid,
        string torrentFile,
        string[] webSeedUris, int webSeedUrisCount,
        Aria2Option[] options, int optionsCount,
        int position);

    [LibraryImport(LibraryName)]
    public static partial int GetActiveDownload(nint session, out nint gids);

    [LibraryImport(LibraryName)]
    public static partial int RemoveDownload(nint session, ulong gid, int force);

    [LibraryImport(LibraryName)]
    public static partial int PauseDownload(nint session, ulong gid, int force);

    [LibraryImport(LibraryName)]
    public static partial int UnpauseDownload(nint session, ulong gid);

    [LibraryImport(LibraryName)]
    public static partial int ChangePosition(nint session, ulong gid, int pos, OffsetMode how);

    [LibraryImport(LibraryName)]
    public static partial int ChangeOption(nint session, ulong gid, Aria2Option[] options, int optionsCount);

    // Global options and stats

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? GetGlobalOption(nint session, string name);

    [LibraryImport(LibraryName)]
    public static partial int GetGlobalOptions(nint session, out nint options);

    [LibraryImport(LibraryName)]
    public static partial int ChangeGlobalOption(nint session, Aria2Option[] options, int optionsCount);

    [LibraryImport(LibraryName)]
    public static partial void GetGlobalStat(nint session, out NativeGlobalStat stat);

    /// <summary>Counts the nodes in the DHT routing tables. Must be called on the engine thread.</summary>
    [LibraryImport(LibraryName)]
    public static partial int GetDhtNodeCount(out int ipv4, out int ipv6);

    // Download handles

    [LibraryImport(LibraryName)]
    public static partial nint GetDownloadHandle(nint session, ulong gid);

    [LibraryImport(LibraryName)]
    public static partial void DeleteDownloadHandle(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetStatus(nint handle);

    [LibraryImport(LibraryName)]
    public static partial long DownloadHandleGetTotalLength(nint handle);

    [LibraryImport(LibraryName)]
    public static partial long DownloadHandleGetCompletedLength(nint handle);

    [LibraryImport(LibraryName)]
    public static partial long DownloadHandleGetUploadLength(nint handle);

    /// <summary>The piece bitfield, hex-encoded as in aria2's RPC interface.</summary>
    [LibraryImport(LibraryName)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? DownloadHandleGetBitfieldHex(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetDownloadSpeed(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetUploadSpeed(nint handle);

    /// <summary>The BitTorrent info hash, hex-encoded as in aria2's RPC interface.</summary>
    [LibraryImport(LibraryName)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? DownloadHandleGetInfoHashHex(nint handle);

    [LibraryImport(LibraryName)]
    public static partial long DownloadHandleGetPieceLength(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetNumPieces(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetConnections(nint handle);

    /// <summary>Counts the connected peers that are seeders. 0 unless the download is a running torrent.</summary>
    [LibraryImport(LibraryName)]
    public static partial int GetSeederCount(nint session, ulong gid);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetErrorCode(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetFollowedBy(nint handle, out nint gids);

    [LibraryImport(LibraryName)]
    public static partial ulong DownloadHandleGetFollowing(nint handle);

    [LibraryImport(LibraryName)]
    public static partial ulong DownloadHandleGetBelongsTo(nint handle);

    [LibraryImport(LibraryName)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? DownloadHandleGetDir(nint handle);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetNumFiles(nint handle);

    /// <summary><paramref name="index" /> is 1-based, as in aria2::DownloadHandle::getFile.</summary>
    [LibraryImport(LibraryName)]
    public static partial void DownloadHandleGetFile(nint handle, int index, out NativeFileData file);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetFiles(nint handle, out nint files);

    [LibraryImport(LibraryName)]
    public static partial void DownloadHandleGetBtMetaInfo(nint handle, out NativeBtMetaInfoData info);

    [LibraryImport(LibraryName, StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalUsing(typeof(NativeStringMarshaller))]
    public static partial string? DownloadHandleGetOption(nint handle, string name);

    [LibraryImport(LibraryName)]
    public static partial int DownloadHandleGetOptions(nint handle, out nint options);

    // Releasing native allocations

    [LibraryImport(LibraryName)]
    public static partial void FreeString(nint s);

    [LibraryImport(LibraryName)]
    public static partial void FreeGidArray(nint gids);

    [LibraryImport(LibraryName)]
    public static partial void FreeKeyValArray(nint options, int count);

    [LibraryImport(LibraryName)]
    public static partial void FreeFileData(ref NativeFileData file);

    [LibraryImport(LibraryName)]
    public static partial void FreeFileDataArray(nint files, int count);

    [LibraryImport(LibraryName)]
    public static partial void FreeBtMetaInfoData(ref NativeBtMetaInfoData info);
}