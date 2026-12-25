namespace Aria2;

/// <summary>The DHT nodes in the routing tables, other than those that stopped responding.</summary>
public readonly record struct DhtNodeCount(int IPv4, int IPv6)
{
    /// <summary>The number that torrent clients usually show.</summary>
    public int Total => IPv4 + IPv6;
}
