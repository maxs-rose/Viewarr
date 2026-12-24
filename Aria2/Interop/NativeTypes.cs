using System.Runtime.InteropServices;

namespace Aria2.Interop;

// These mirror the types in Native/src/aria2.cpp. Keep field order and widths in sync.

/// <summary>Matches aria2::DownloadEvent.</summary>
internal enum DownloadEvent
{
    Start = 1,
    Pause,
    Stop,
    Complete,
    Error,
    BtComplete
}

/// <summary>Matches aria2::Logger::LEVEL. The lowercase names are the values of aria2's log-level option.</summary>
internal enum NativeLogLevel
{
    Debug = 1,
    Info = 2,
    Notice = 4,
    Warn = 8,
    Error = 16
}

/// <summary>The values of aria2::error_code::Value that need special handling.</summary>
internal enum NativeErrorCode
{
    DuplicateDownload = 11,
    DuplicateInfoHash = 12,
    FileAlreadyExists = 13,
    FileRenamingFailed = 14
}

/// <summary>Matches aria2::RUN_MODE.</summary>
internal enum RunMode
{
    Default = 0,
    Once = 1
}

/// <summary>Matches aria2::OffsetMode.</summary>
internal enum OffsetMode
{
    Set = 0,
    Cur = 1,
    End = 2
}

/// <summary>Matches aria2::UriStatus.</summary>
internal enum UriStatus
{
    Used = 0,
    Waiting = 1
}

/// <summary>Matches aria2::BtFileMode.</summary>
internal enum BtFileMode
{
    None = 0,
    Single = 1,
    Multi = 2
}

/// <summary>
///     An aria2 option as a pair of UTF-8 C strings. Arrays returned by the native library must be
///     released with <see cref="NativeMethods.FreeKeyValArray" />.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly record struct NativeKeyVal(nint Key, nint Value);

[StructLayout(LayoutKind.Sequential)]
internal struct NativeUriData
{
    public nint Uri;
    public UriStatus Status;
}

/// <summary>
///     Mirrors aria2::FileData. Release with <see cref="NativeMethods.FreeFileData" /> (single) or
///     <see cref="NativeMethods.FreeFileDataArray" /> (array).
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct NativeFileData
{
    public int Index;
    public nint Path;
    public long Length;
    public long CompletedLength;
    public int Selected;
    public nint Uris; // NativeUriData*
    public int UrisCount;
}

/// <summary>
///     Mirrors aria2::BtMetaInfoData, with the announce tiers flattened into <see cref="AnnounceUris" />
///     and each tier's length in <see cref="TierSizes" />. Release with
///     <see cref="NativeMethods.FreeBtMetaInfoData" />.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct NativeBtMetaInfoData
{
    public nint AnnounceUris; // char**
    public nint TierSizes; // int32_t*
    public int TierCount;
    public int AnnounceUrisCount;
    public nint Comment;
    public long CreationDate;
    public BtFileMode Mode;
    public nint Name;
}

[StructLayout(LayoutKind.Sequential)]
internal struct NativeGlobalStat
{
    public int DownloadSpeed;
    public int UploadSpeed;
    public int NumActive;
    public int NumWaiting;
    public int NumStopped;
}
