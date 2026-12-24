using System.Xml.Serialization;

namespace Viewarr.Modules.Downloads.Contracts.XmlRpc;

public sealed class XmlRpcValue
{
    [XmlElement("string", typeof(string))]
    [XmlElement("int", typeof(int))]
    [XmlElement("array", typeof(XmlRpcArray))]
    [XmlElement("struct", typeof(XmlRpcStruct))]
    public object? Value { get; set; }

    public static implicit operator XmlRpcValue(string value)
    {
        return new XmlRpcValue { Value = value };
    }

    public static implicit operator XmlRpcValue(int value)
    {
        return new XmlRpcValue { Value = value };
    }

    public static implicit operator XmlRpcValue(XmlRpcStruct value)
    {
        return new XmlRpcValue { Value = value };
    }

    public static XmlRpcValue Array(IEnumerable<string> values)
    {
        return new XmlRpcValue { Value = new XmlRpcArray { Values = [..values.Select(x => (XmlRpcValue)x)] } };
    }

    public static XmlRpcValue Array(IEnumerable<XmlRpcValue> values)
    {
        return new XmlRpcValue { Value = new XmlRpcArray { Values = [..values.Select(x => x)] } };
    }
}

public sealed class XmlRpcArray
{
    [XmlArray("data")] [XmlArrayItem("value")]
    public List<XmlRpcValue> Values { get; set; } = [];
}

public sealed class XmlRpcStruct
{
    [XmlElement("member")]
    public List<XmlRpcStructMember> Members { get; set; } = [];

    public static XmlRpcStruct Of(params (string Name, XmlRpcValue Value)[] members)
    {
        return new XmlRpcStruct
        {
            Members = [..members.Select(x => new XmlRpcStructMember { Name = x.Name, Value = x.Value })]
        };
    }
}

public sealed class XmlRpcStructMember
{
    [XmlElement("name")] public required string Name { get; set; }
    [XmlElement("value")] public required XmlRpcValue Value { get; set; }
}