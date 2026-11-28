namespace TaskList.Presentation.Http;

/// <summary>Содержит статус, заголовки и тело подготовленного ответа.</summary>
public sealed record HttpResponse(int StatusCode, IReadOnlyDictionary<string, string> Headers, string Body)
{
    /// <summary>Создаёт текстовый ответ в UTF-8.</summary>
    public HttpResponse(int statusCode, string body)
        : this(statusCode, new Dictionary<string, string> { ["Content-Type"] = "text/plain; charset=utf-8" }, body)
    {
    }
}
