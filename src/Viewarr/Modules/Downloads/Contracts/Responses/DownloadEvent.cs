using System.Text.Json.Serialization;

namespace Viewarr.Modules.Downloads.Contracts.Responses;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type", InferClosedTypePolymorphism = true)]
public closed record DownloadEvent;

public sealed record DownloadHeartbeat : DownloadEvent;

public sealed record DownloadProgressUpdated(Guid Id) : DownloadEvent;