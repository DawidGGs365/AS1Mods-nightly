// Polyfill so C# records compile on net48.
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
