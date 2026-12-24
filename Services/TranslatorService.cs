
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Task7.Models;

namespace Task7.Services;

public class TranslatorService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TranslatorService> _logger;

    public TranslatorService(
        HttpClient httpClient,
        ILogger<TranslatorService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<TranslationResponse?> TranslateAsync(
        string text,
        string toLanguage)
    {
        try
        {
            var request = new
            {
                q = text,
                source = "auto",
                target = toLanguage,
                format = "text"
            };

            var response = await _httpClient.PostAsJsonAsync(
                "translate",
                request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<LibreTranslateResponse>();

            if (result == null ||
                string.IsNullOrWhiteSpace(result.TranslatedText))
            {
                throw new InvalidOperationException(
                    "Translation service returned an empty response.");
            }

            return new TranslationResponse
            {
                OriginalText = text,
                TranslatedText = result.TranslatedText,
                ToLanguage = toLanguage,
                TranslatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LibreTranslate error");
            throw;
        }
    }

    private class LibreTranslateResponse
    {
        [JsonPropertyName("translatedText")]
        public string TranslatedText { get; set; } = string.Empty;
    }
}
