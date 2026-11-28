using System.Collections.Specialized;

namespace TaskList.Presentation.Http;

/// <summary>Передаёт данные запроса из хоста в конвейер.</summary>
public sealed record RequestContext(string Method, string Path, NameValueCollection Query,
    NameValueCollection Headers, Stream Body)
{
    public int? UserId { get; init; }
    public bool IsSecureConnection { get; init; }
    public string? ServerOrigin { get; init; }
}
