using System.Net;
using System.Text;
using TaskList.Presentation.Http;

namespace TaskList.Web.Http;

/// <summary>Записывает подготовленный ответ в HttpListenerResponse.</summary>
internal static class ResponseWriter
{
    /// <summary>Отправляет статус, заголовки и тело в UTF-8, затем закрывает ответ.</summary>
    public static async Task WriteAsync(HttpListenerResponse target, HttpResponse response)
    {
        var body = Encoding.UTF8.GetBytes(response.Body);
        target.StatusCode = response.StatusCode;
        foreach (var (name, value) in response.Headers)
            target.Headers[name] = value;

        target.ContentLength64 = body.Length;
        await target.OutputStream.WriteAsync(body);
        target.Close();
    }
}
