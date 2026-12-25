using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using FastEndpoints;
using Microsoft.Extensions.Options;
using Viewarr.Modules.Downloads.Contracts.Requests;
using Viewarr.Modules.Downloads.Contracts.Responses;
using Viewarr.Modules.Downloads.Contracts.XmlRpc;
using Viewarr.Modules.Downloads.Options;
using Viewarr.Modules.Downloads.Services;

namespace Viewarr.Modules.Downloads.Endpoints;

public sealed class Aria2XmlRpcProxy(DownloadManager manager, IOptions<DownloadConfig> options) : Endpoint<Aria2XmlRpcRequest>
{
    private static readonly XmlSerializer Serializer = new(typeof(MethodResponse));
    private static readonly XmlSerializerNamespaces SerializerNamespaces;
    private static readonly XmlWriterSettings Settings;
    private readonly DownloadConfig _config = options.Value;

    static Aria2XmlRpcProxy()
    {
        SerializerNamespaces = new XmlSerializerNamespaces();
        SerializerNamespaces.Add("", "");

        Settings = new XmlWriterSettings
        {
            Indent = true,
            Async = true
        };
    }

    public override void Configure()
    {
        Post("rpc");
        Group<DownloadGroup>();
        Description(o => o.Accepts<Aria2XmlRpcRequest>("text/xml", "application/xml"));
        RequestBinder(new Binder());
    }

    public override async Task HandleAsync(Aria2XmlRpcRequest req, CancellationToken ct)
    {
        Logger.LogInformation("Rpc Request: {@Req}", req);

        IXmlRpcResponse response = req switch
        {
            Aria2XmlVersion => new Aria2GetVersionResponse("1.37.0", ["BitTorrent", "HTTPS", "Message Digest", "XML-RPC"]),
            Aria2XmlAddUri addUri => new Aria2GidResponse(await manager.AddUri(addUri.Uri, string.IsNullOrWhiteSpace(addUri.Dir) ? _config.DefaultPath : addUri.Dir, ct)),
            Aria2XmlAddTorrent addTorrent => new Aria2GidResponse(await manager.AddTorrent(addTorrent.TorrentBytes,
                string.IsNullOrWhiteSpace(addTorrent.Dir) ? _config.DefaultPath : addTorrent.Dir, ct)),
            Aria2XmlGetGlobalOption => new Aria2GetGlobalOptionResponse(_config.DefaultPath),
            Aria2XmlForceRemove forceRemove => await manager.CancelDownload(forceRemove.Id, ct) ? new Aria2GidResponse(forceRemove.Id) : new XmlRpcFaultResponse(1, "Failed to cancel dowload"),
            Aria2XmlRemoveDownloadResult removeFiles => await manager.RemoveDownloadResult(removeFiles.Id, false, ct) ? new Aria2OkResponse() : new XmlRpcFaultResponse(1, "Failed to delete files"),
            Aria2XmlTellStatus status => await manager.GetDownload(status.Id, ct) is { } download
                ? new Aria2StatusResponse(status.Id, download)
                : new XmlRpcFaultResponse(1, $"No such download for GID#{status.Id}"),
            Aria2XmlTellActive => new Aria2AllStatusResponse(await manager.ActiveDownloads(ct)),
            Aria2XmlTellWaiting => new Aria2AllStatusResponse(await manager.PendingDownloads(ct)),
            Aria2XmlTellStopped => new Aria2AllStatusResponse(await manager.FinishedDownloads(ct)),
            Aria2XmlInvalid invalid => new XmlRpcFaultResponse(1, invalid.Error)
        };

        Logger.LogInformation("Response: {@Res}", response);

        await Serialize(response, ct);
    }

    private async Task Serialize(IXmlRpcResponse res, CancellationToken ct)
    {
        var methodResponse = MethodResponse.From(res);
        await using var sw = new Utf8StringWriter();
        await using var xw = XmlWriter.Create(sw, Settings);
        Serializer.Serialize(xw, methodResponse, SerializerNamespaces);

        await Send.StringAsync(sw.ToString(), contentType: "text/xml", cancellation: ct);
    }

    private sealed class Binder : IRequestBinder<Aria2XmlRpcRequest>
    {
        public async ValueTask<Aria2XmlRpcRequest> BindAsync(BinderContext ctx, CancellationToken ct)
        {
            string? method = null;

            try
            {
                using var reader = XmlReader.Create(ctx.HttpContext.Request.Body, new XmlReaderSettings { Async = true });
                var root = (await XDocument.LoadAsync(reader, LoadOptions.None, ct)).Root;

                method = root?.Element("methodName")?.Value.Trim();
                if (string.IsNullOrEmpty(method))
                    return new Aria2XmlInvalid(string.Empty, "Missing methodName");

                var args = root!
                    .Element("params")?
                    .Elements("param")
                    .Select(x => Parse(x.Element("value")))
                    .ToList() ?? [];

                string? authToken = null;
                if (args.FirstOrDefault() is string s && s.StartsWith("token:", StringComparison.Ordinal))
                {
                    authToken = s;
                    args.RemoveAt(0);
                }

                return method switch
                {
                    "aria2.getVersion" => new Aria2XmlVersion(authToken),
                    "aria2.addUri" => new Aria2XmlAddUri(authToken, [..args]),
                    "aria2.addTorrent" => new Aria2XmlAddTorrent(authToken, [..args]),
                    "aria2.getGlobalOption" => new Aria2XmlGetGlobalOption(authToken),
                    "aria2.forceRemove" => new Aria2XmlForceRemove(authToken, [..args]),
                    "aria2.removeDownloadResult" => new Aria2XmlRemoveDownloadResult(authToken, [..args]),
                    "aria2.tellStatus" => new Aria2XmlTellStatus(authToken, [..args]),
                    "aria2.tellActive" => new Aria2XmlTellActive(authToken, [..args]),
                    "aria2.tellWaiting" => new Aria2XmlTellWaiting(authToken, [..args]),
                    "aria2.tellStopped" => new Aria2XmlTellStopped(authToken, [..args]),
                    _ => new Aria2XmlInvalid(method, $"No such method: {method}")
                };
            }
            catch (Exception e) when (e is XmlException or FormatException or OverflowException or ArgumentException)
            {
                return new Aria2XmlInvalid(method ?? string.Empty, $"Invalid request: {e.Message}");
            }
        }

        private static object Parse(XElement? value)
        {
            if (value is null) throw new FormatException("Missing value");

            if (value.Elements().FirstOrDefault() is not { } typed) return value.Value;

            return typed switch
            {
                { Name.LocalName: "string", Value: var data } => data,
                { Name.LocalName: "int" or "i4", Value: var data } => XmlConvert.ToInt32(data),
                { Name.LocalName: "boolean", Value: var data } => XmlConvert.ToBoolean(data),
                { Name.LocalName: "double", Value: var data } => XmlConvert.ToDouble(data),
                { Name.LocalName: "base64", Value: var data } => Convert.FromBase64String(data),
                { Name.LocalName: "array" } t => t.Element("data")?.Elements("value").Select(Parse).ToList() ?? [],
                { Name.LocalName: "struct" } t => t.Elements("member").ToDictionary(
                    x => x.Element("name")?.Value ?? throw new FormatException("Struct member without a name"),
                    x => Parse(x.Element("value"))),
                { Name.LocalName: var type } => throw new FormatException($"Unsupported value type: {type}")
            };
        }
    }

    private class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding { get; } = new UTF8Encoding(false);
    }
}