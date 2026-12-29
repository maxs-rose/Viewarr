using Viewarr.Modules.Discover.Contracts.Requests;

namespace Viewarr.Modules.Discover.Mappers;

internal static class LanguageMapper
{
    public static string? ToLanguageCode(TvLanguage? language)
    {
        return language?.ToString().ToLowerInvariant();
    }
}
