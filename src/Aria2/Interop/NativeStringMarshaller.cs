using System.Runtime.InteropServices.Marshalling;

namespace Aria2.Interop;

/// <summary>
///     Copies a UTF-8 string returned by the native library, then releases it with
///     <see cref="NativeMethods.FreeString" />. The built-in marshalling would use .NET's allocator for that,
///     but the native library allocates with malloc.
/// </summary>
[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedOut, typeof(NativeStringMarshaller))]
internal static unsafe class NativeStringMarshaller
{
    public static string? ConvertToManaged(byte* unmanaged)
    {
        return Utf8StringMarshaller.ConvertToManaged(unmanaged);
    }

    public static void Free(byte* unmanaged)
    {
        NativeMethods.FreeString((nint)unmanaged);
    }
}