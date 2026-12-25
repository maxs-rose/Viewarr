using System.Runtime.InteropServices.Marshalling;

namespace Aria2.Interop;

/// <summary>An aria2 option, passed to the native library as a <see cref="NativeKeyVal" />.</summary>
[NativeMarshalling(typeof(Aria2OptionMarshaller))]
internal readonly record struct Aria2Option(string Key, string Value);

/// <summary>
///     Marshals one option. The generated code applies it to every element of an array, and frees them all
///     after the call, so the native side must copy what it wants to keep.
/// </summary>
[CustomMarshaller(typeof(Aria2Option), MarshalMode.Default, typeof(Aria2OptionMarshaller))]
internal static unsafe class Aria2OptionMarshaller
{
    public static NativeKeyVal ConvertToUnmanaged(Aria2Option managed)
    {
        return new NativeKeyVal(
            (nint)Utf8StringMarshaller.ConvertToUnmanaged(managed.Key),
            (nint)Utf8StringMarshaller.ConvertToUnmanaged(managed.Value));
    }

    public static void Free(NativeKeyVal unmanaged)
    {
        Utf8StringMarshaller.Free((byte*)unmanaged.Key);
        Utf8StringMarshaller.Free((byte*)unmanaged.Value);
    }
}