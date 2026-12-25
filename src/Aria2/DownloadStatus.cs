namespace Aria2;

/// <summary>The state of a download, or how it ended. Values match aria2::DownloadStatus.</summary>
public enum DownloadStatus
{
    Active = 0,
    Waiting = 1,
    Paused = 2,
    Complete = 3,
    Error = 4,
    Removed = 5
}
