namespace Task7.Models;

public class TranslationResponse
{
    public string OriginalText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    public string ToLanguage { get; set; } = string.Empty;
    public DateTime TranslatedAt { get; set; }
}
