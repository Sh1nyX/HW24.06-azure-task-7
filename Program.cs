using Task7.Models;
using Task7.Services;
using System.Net.Http;

const string HtmlPage = """
<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Azure Translator Demo</title>
    <style>
        body { font-family: Arial, sans-serif; max-width: 700px; margin: 40px auto; padding: 0 20px; }
        textarea, select, button { width: 100%; margin-top: 10px; padding: 10px; font-size: 16px; }
        textarea { height: 100px; }
        button { background-color: #0078d4; color: white; border: none; cursor: pointer; }
        button:hover { background-color: #005a9e; }
        #result, #history { margin-top: 20px; padding: 15px; background: #f4f4f4; border-radius: 5px; }
        .history-item { margin-bottom: 10px; border-bottom: 1px solid #ddd; padding-bottom: 10px; }
    </style>
</head>
<body>
    <h1>Azure Translator API Demo</h1>
    <p>Введіть текст українською (або будь-якою мовою) та оберіть мову перекладу.</p>

    <textarea id="text" placeholder="Введіть текст для перекладу..."></textarea>

    <select id="toLanguage">
        <option value="en">Англійська (en)</option>
        <option value="ru">Російська (ru)</option>
        <option value="uk">Українська (uk)</option>
    </select>

    <button onclick="translateText()">Перекласти</button>

    <div id="result"></div>
    <h2>Історія перекладів</h2>
    <button onclick="loadHistory()">Оновити історію</button>
    <div id="history"></div>

    <script>
        async function translateText() {
            const text = document.getElementById('text').value;
            const toLanguage = document.getElementById('toLanguage').value;
            const resultDiv = document.getElementById('result');

            resultDiv.innerHTML = '<p>Завантаження...</p>';

            try {
                const response = await fetch('/api/translate', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ text, toLanguage })
                });

                const data = await response.json();

                if (response.ok) {
                    resultDiv.innerHTML = `<p><strong>Оригінал:</strong> ${escapeHtml(data.originalText)}</p>
                                           <p><strong>Переклад (${data.toLanguage}):</strong> ${escapeHtml(data.translatedText)}</p>`;
                    loadHistory();
                } else {
                    resultDiv.innerHTML = `<p style="color:red">Помилка: ${escapeHtml(data.detail || 'Невідома помилка')}</p>`;
                }
            } catch (error) {
                resultDiv.innerHTML = `<p style="color:red">Помилка з'єднання: ${escapeHtml(error.message)}</p>`;
            }
        }

        async function loadHistory() {
            const historyDiv = document.getElementById('history');
            historyDiv.innerHTML = '<p>Завантаження...</p>';

            try {
                const response = await fetch('/api/history');
                const data = await response.json();

                if (data.length === 0) {
                    historyDiv.innerHTML = '<p>Історія порожня.</p>';
                    return;
                }

                historyDiv.innerHTML = data.map(item => `
                    <div class="history-item">
                        <strong>${escapeHtml(item.originalText)}</strong> →
                        ${escapeHtml(item.translatedText)} (${item.toLanguage})<br>
                        <small>${new Date(item.translatedAt).toLocaleString()}</small>
                    </div>
                `).join('');
            } catch (error) {
                historyDiv.innerHTML = `<p style="color:red">Помилка завантаження історії: ${escapeHtml(error.message)}</p>`;
            }
        }

        function escapeHtml(text) {
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }

        loadHistory();
    </script>
</body>
</html>
""";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TranslationHistoryService>();
builder.Services.AddHttpClient<TranslatorService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["LibreTranslate:Endpoint"]!);

    client.Timeout = TimeSpan.FromMinutes(3);
});

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/", () => Results.Content(HtmlPage, "text/html; charset=utf-8"));

app.MapPost("/api/translate", async (TranslationRequest request, TranslatorService translator, TranslationHistoryService history) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
    {
        return Results.BadRequest(new { error = "Text is required." });
    }

    if (string.IsNullOrWhiteSpace(request.ToLanguage))
    {
        request.ToLanguage = "en";
    }

    try
    {
        var result = await translator.TranslateAsync(request.Text, request.ToLanguage);

        if (result == null)
        {
            return Results.Problem("Translation failed.");
        }

        history.Add(result);
        return Results.Ok(result);
    }
    catch (InvalidOperationException ex)
    {
        return Results.Problem(ex.Message);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapGet("/api/history", (TranslationHistoryService history) =>
{
    return Results.Ok(history.GetAll());
});

app.Run();
