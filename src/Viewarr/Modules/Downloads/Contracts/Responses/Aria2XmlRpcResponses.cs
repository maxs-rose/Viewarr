using System.Collections.Immutable;
using Viewarr.Modules.Downloads.Contracts.XmlRpc;
using Viewarr.Modules.Downloads.Jobs;

namespace Viewarr.Modules.Downloads.Contracts.Responses;

public interface IXmlRpcResponse
{
    XmlRpcValue ToValue();
}

public sealed record XmlRpcFaultResponse(int Code, string Message) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return XmlRpcStruct.Of(("faultCode", Code), ("faultString", Message));
    }
}

public sealed record Aria2GetVersionResponse(string Version, ImmutableArray<string> Features) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return XmlRpcStruct.Of(("enabledFeatures", XmlRpcValue.Array(Features)), ("version", Version));
    }
}

public sealed record Aria2GidResponse(Guid Gid) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        // Since sonarr only look at this as a string we dont need to be too strict on following the spec here
        return $"{Gid}";
    }
}

public sealed record Aria2GetGlobalOptionResponse(string DownloadDir) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return XmlRpcStruct.Of(("dir", DownloadDir));
    }
}

public sealed record Aria2OkResponse : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return "OK";
    }
}

public sealed record Aria2AllStatusResponse(Dictionary<Guid, DownloadResult> Status) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return XmlRpcValue.Array(Status.Select(x => new Aria2StatusResponse(x.Key, x.Value).ToValue()));
    }
}

public sealed record Aria2StatusResponse(Guid Id, DownloadResult Status) : IXmlRpcResponse
{
    public XmlRpcValue ToValue()
    {
        return XmlRpcStruct.Of(
            ("gid", $"{Id}"),
            ("status", Status.Status switch
            {
                DownloadJobStatus.Pending => "waiting",
                DownloadJobStatus.Downloading => "active",
                DownloadJobStatus.Finished => "complete",
                DownloadJobStatus.Failed => "error",
                DownloadJobStatus.Cancelled => "removed",
                _ => throw new ArgumentOutOfRangeException()
            }),
            ("totalLength", $"{Status.TotalLength}"),
            ("completedLength", $"{Status.CompletedLength}"),
            ("uploadLength", $"{Status.CompletedLength}"),
            ("downloadSpeed", $"{Status.DownloadSpeed}"),
            ("infoHash", Status.InfoHash ?? string.Empty),
            ("files", XmlRpcValue.Array(Status.Files.Count > 0 ? Status.Files.Select(x => (XmlRpcValue)XmlRpcStruct.Of(("path", x.Path))) : [XmlRpcStruct.Of(("path", "[METADATA]"))])),
            ("bittorrent", XmlRpcStruct.Of(("info", XmlRpcStruct.Of(("name", Status.TorrentName ?? string.Empty)))))
        );
    }
}