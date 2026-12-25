using System.Runtime.InteropServices.Marshalling;

namespace Aria2.Interop;

/// <summary>An aria2 option, passed to the native library as a <see cref="NativeKeyVal" />.</summary>
[NativeMarshalling(typeof(Aria2OptionMarshaller))]
internal readonly record struct Aria2Option(string Key, string Value);