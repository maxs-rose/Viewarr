namespace Aria2;

/// <summary>A snapshot of a running download. <see cref="TotalLength" /> is 0 until the size is known.</summary>
public readonly record struct DownloadProgress(long CompletedLength, long TotalLength, int DownloadSpeedBytesPerSec, int Connections);
