namespace Aria2;

/// <summary>The state of a download, with the fields of aria2's <c>tellStatus</c> that its library API exposes.</summary>
/// <param name="Id">The ID the download was started with, rather than aria2's GID.</param>
/// <param name="Status">
///     A torrent stays <see cref="DownloadStatus.Active" /> until aria2 stops it, slightly after its content is complete.
/// </param>
/// <param name="TotalLength">0 until the size is known.</param>
/// <param name="CompletedLength">Includes partially downloaded pieces, unlike the lengths of the individual files.</param>
/// <param name="UploadLength">The number of bytes uploaded.</param>
/// <param name="DownloadSpeed">In bytes per second.</param>
/// <param name="UploadSpeed">In bytes per second.</param>
/// <param name="Connections">The number of connected peers or servers.</param>
/// <param name="Seeders">How many of the connected peers have the whole torrent. 0 for other downloads.</param>
/// <param name="PieceLength">In bytes.</param>
/// <param name="NumPieces">The number of pieces.</param>
/// <param name="Bitfield">The downloaded pieces in hexadecimal, highest bit first, or null if it has not started.</param>
/// <param name="ErrorCode">aria2's exit status for the download, 0 meaning success, or null if it has not stopped.</param>
/// <param name="Directory">The directory the files are saved to.</param>
/// <param name="Files">For a magnet link, not the real files until its metadata has been downloaded.</param>
/// <param name="Torrent">Null unless this is a BitTorrent download.</param>
public sealed record DownloadInfo(
    Guid Id,
    DownloadStatus Status,
    long TotalLength,
    long CompletedLength,
    long UploadLength,
    int DownloadSpeed,
    int UploadSpeed,
    int Connections,
    int Seeders,
    long PieceLength,
    int NumPieces,
    string? Bitfield,
    int? ErrorCode,
    string Directory,
    IReadOnlyList<DownloadFile> Files,
    TorrentInfo? Torrent);

/// <summary>A file of a download.</summary>
/// <param name="Index">The position of the file in the download, starting at 1.</param>
/// <param name="Path">Empty until aria2 has named the file.</param>
/// <param name="Length">In bytes.</param>
/// <param name="CompletedLength">Only counts completed pieces.</param>
/// <param name="Selected">Whether the file is to be downloaded.</param>
/// <param name="Uris">The URIs the file can be downloaded from.</param>
public sealed record DownloadFile(int Index, string Path, long Length, long CompletedLength, bool Selected, IReadOnlyList<DownloadFileUri> Uris);

/// <param name="Uri">The URI.</param>
/// <param name="Used">Whether the URI is in use, rather than waiting to be.</param>
public sealed record DownloadFileUri(string Uri, bool Used);

/// <summary>What is known of a torrent. For a magnet link, most of it is missing until its metadata has been downloaded.</summary>
/// <param name="InfoHash">In lowercase hexadecimal.</param>
/// <param name="Name">The name in the info dictionary.</param>
/// <param name="Mode">Whether the torrent has one or multiple files.</param>
/// <param name="Comment">The comment of the torrent.</param>
/// <param name="CreationDate">Null if the torrent does not say.</param>
/// <param name="AnnounceList">The tracker URIs, by tier.</param>
public sealed record TorrentInfo(
    string InfoHash,
    string? Name,
    TorrentFileMode Mode,
    string? Comment,
    DateTimeOffset? CreationDate,
    IReadOnlyList<IReadOnlyList<string>> AnnounceList);

/// <summary>Values match aria2::BtFileMode.</summary>
public enum TorrentFileMode
{
    None = 0,
    Single = 1,
    Multi = 2
}
