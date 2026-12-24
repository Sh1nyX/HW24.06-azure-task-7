using System.Collections.Concurrent;
using Task7.Models;

namespace Task7.Services;

public class TranslationHistoryService
{
    private readonly ConcurrentBag<TranslationResponse> _history = new();

    public void Add(TranslationResponse translation)
    {
        if (translation != null)
        {
            _history.Add(translation);
        }
    }

    public IReadOnlyList<TranslationResponse> GetAll()
    {
        return _history.OrderByDescending(t => t.TranslatedAt).ToList();
    }
}
