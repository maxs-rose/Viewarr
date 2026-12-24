using System.Runtime.InteropServices;

namespace Aria2.Interop;

/// <summary>
///     aria2 options marshalled to a <see cref="NativeKeyVal" /> array. Owns the UTF-8 copies of
///     every key and value, so keep it alive (with <c>using</c>) for the duration of the native call.
/// </summary>
internal readonly struct NativeOptions(IEnumerable<(string Key, string Value)> options) : IDisposable
{
    public NativeKeyVal[] Items { get; } =
    [
        .. options.Select(o => new NativeKeyVal(Marshal.StringToCoTaskMemUTF8(o.Key), Marshal.StringToCoTaskMemUTF8(o.Value)))
    ];

    public void Dispose()
    {
        foreach (var (key, value) in Items)
        {
            Marshal.FreeCoTaskMem(key);
            Marshal.FreeCoTaskMem(value);
        }
    }
}
