using System.Xml.Serialization;
using Viewarr.Modules.Downloads.Contracts.Responses;

namespace Viewarr.Modules.Downloads.Contracts.XmlRpc;

[XmlRoot("methodResponse")]
public sealed class MethodResponse
{
    private MethodResponse()
    {
    }

    [XmlArray("params")] [XmlArrayItem("param")]
    public List<Param>? Params { get; set; }

    [XmlElement("fault")] public Param? Fault { get; set; }

    public static MethodResponse From(IXmlRpcResponse response)
    {
        var param = new Param { Value = response.ToValue() };

        return response is XmlRpcFaultResponse
            ? new MethodResponse { Fault = param }
            : new MethodResponse { Params = [param] };
    }
}

public sealed class Param
{
    [XmlElement("value")] public required XmlRpcValue Value { get; set; }
}