using Microsoft.Extensions.Localization;
using System.Net.Http.Json;

namespace MedicalInsurance.Blazor.Services;

public class HybridStringLocalizer : IStringLocalizer
{
    private readonly IStringLocalizer _defaultLocalizer;
    private readonly HttpClient _httpClient;
    private readonly string _culture;
    private Dictionary<string, string> _dbOverrides = new();
    private bool _isLoaded;

    public HybridStringLocalizer(IStringLocalizer defaultLocalizer, HttpClient httpClient, string culture)
    {
        _defaultLocalizer = defaultLocalizer;
        _httpClient = httpClient;
        _culture = culture;
    }

    public LocalizedString this[string name]
    {
        get
        {
            if (_dbOverrides.TryGetValue(name, out var dbValue))
            {
                return new LocalizedString(name, dbValue, false);
            }
            
            // Fallback to the .resx localizer
            return _defaultLocalizer[name];
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            if (_dbOverrides.TryGetValue(name, out var dbValue))
            {
                var formatted = string.Format(dbValue, arguments);
                return new LocalizedString(name, formatted, false);
            }
            
            // Fallback to the .resx localizer
            return _defaultLocalizer[name, arguments];
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        // For simplicity, we just return the default .resx strings.
        // A complete implementation would merge _dbOverrides keys with the .resx keys.
        return _defaultLocalizer.GetAllStrings(includeParentCultures);
    }

    public async Task InitializeAsync()
    {
        if (!_isLoaded)
        {
            try
            {
                var data = await _httpClient.GetFromJsonAsync<Dictionary<string, string>>($"api/localization/{_culture}");
                if (data != null)
                {
                    _dbOverrides = data;
                }
            }
            catch
            {
                // If API fails, _dbOverrides remains empty and we just fallback safely to .resx
            }
            finally
            {
                _isLoaded = true;
            }
        }
    }
}
