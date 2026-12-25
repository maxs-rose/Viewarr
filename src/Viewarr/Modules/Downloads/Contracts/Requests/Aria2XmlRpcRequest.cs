using System.Collections.Immutable;
using Destructurama.Attributed;

namespace Viewarr.Modules.Downloads.Contracts.Requests;

public closed record Aria2XmlRpcRequest(string MethodName, [property: NotLogged] string? AuthToken, ImmutableArray<object> Args);

public sealed record Aria2XmlVersion(string? AuthToken) : Aria2XmlRpcRequest("aria2.getVersion", AuthToken, []);

public sealed record Aria2XmlAddUri(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.addUri", AuthToken, Args)
{
    public string Uri => (string)((List<object>)Args[0])[0];
    public string? Dir => Args.Length >= 2 ? ((Dictionary<string, object>)Args[1]).TryGetValue("dir", out var dir) && dir is string s ? s : null : null;
}

public sealed record Aria2XmlAddTorrent(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.addTorrent", AuthToken, Args)
{
    public byte[] TorrentBytes => (byte[])Args[0];
    public string? Dir => Args.Length >= 3 ? ((Dictionary<string, object>)Args[2]).TryGetValue("dir", out var dir) && dir is string s ? s : null : null;
}

public sealed record Aria2XmlGetGlobalOption(string? AuthToken) : Aria2XmlRpcRequest("aria2.getGlobalOption", AuthToken, []);

public sealed record Aria2XmlForceRemove(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.forceRemove", AuthToken, Args)
{
    public Guid Id => Guid.Parse((string)Args[0]);
}

public sealed record Aria2XmlRemoveDownloadResult(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.removeDownloadResult", AuthToken, Args)
{
    public Guid Id => Guid.Parse((string)Args[0]);
}

public sealed record Aria2XmlTellStatus(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.tellStatus", AuthToken, Args)
{
    public Guid Id => Guid.Parse((string)Args[0]);
}

public sealed record Aria2XmlTellActive(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.tellActive", AuthToken, Args);

public sealed record Aria2XmlTellWaiting(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.tellWaiting", AuthToken, Args);

public sealed record Aria2XmlTellStopped(string? AuthToken, ImmutableArray<object> Args) : Aria2XmlRpcRequest("aria2.tellStopped", AuthToken, Args);

public sealed record Aria2XmlInvalid(string MethodName, string Error) : Aria2XmlRpcRequest(MethodName, null, []);