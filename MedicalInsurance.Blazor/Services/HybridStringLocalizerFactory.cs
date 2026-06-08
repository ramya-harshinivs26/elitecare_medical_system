using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace MedicalInsurance.Blazor.Services;

public class HybridStringLocalizerFactory : IStringLocalizerFactory
{
    private readonly ResourceManagerStringLocalizerFactory _defaultFactory;
    private readonly HttpClient _httpClient;
    private readonly Dictionary<string, HybridStringLocalizer> _cache = new();

    public HybridStringLocalizerFactory(
        IOptions<LocalizationOptions> localizationOptions,
        ILoggerFactory loggerFactory,
        HttpClient httpClient)
    {
        _defaultFactory = new ResourceManagerStringLocalizerFactory(localizationOptions, loggerFactory);
        _httpClient = httpClient;
    }

    public IStringLocalizer Create(Type resourceSource)
    {
        var defaultLocalizer = _defaultFactory.Create(resourceSource);
        return GetOrCreateHybridLocalizer(defaultLocalizer, resourceSource.FullName ?? "unknown");
    }

    public IStringLocalizer Create(string baseName, string location)
    {
        var defaultLocalizer = _defaultFactory.Create(baseName, location);
        return GetOrCreateHybridLocalizer(defaultLocalizer, baseName);
    }

    private IStringLocalizer GetOrCreateHybridLocalizer(IStringLocalizer defaultLocalizer, string resourceName)
    {
        var culture = CultureInfo.CurrentUICulture.Name;
        var cacheKey = $"{culture}_{resourceName}";
        
        if (!_cache.TryGetValue(cacheKey, out var hybridLocalizer))
        {
            hybridLocalizer = new HybridStringLocalizer(defaultLocalizer, _httpClient, culture);
            _cache[cacheKey] = hybridLocalizer;
        }

        return hybridLocalizer;
    }
}
