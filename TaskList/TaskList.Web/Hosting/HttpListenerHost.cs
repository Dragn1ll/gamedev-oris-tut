using System.Net;
using TaskList.Presentation.Http;
using TaskList.Presentation.Middleware;
using TaskList.Web.Http;

namespace TaskList.Web.Hosting;

/// <summary>Принимает HTTP-запросы и передаёт их в конвейер Presentation.</summary>
internal sealed class HttpListenerHost
{
    private readonly RequestPipeline _pipeline;

    /// <summary>Задаёт конвейер для обработки входящих запросов.</summary>
    public HttpListenerHost(RequestPipeline pipeline)
    {
        _pipeline = pipeline;
    }

    /// <summary>Принимает запросы по заданному адресу до нажатия Ctrl+C.</summary>
    public async Task RunAsync(string prefix)
    {
        using var listener = new HttpListener();
        var shutdown = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        listener.Prefixes.Add(prefix);

        ConsoleCancelEventHandler cancel = (_, args) =>
        {
            args.Cancel = true;
            shutdown.TrySetResult();
        };

        Console.CancelKeyPress += cancel;
        try
        {
            listener.Start();
            Console.WriteLine($"Сервер слушает {prefix}");

            var serving = ServeAsync(listener);
            if (await Task.WhenAny(serving, shutdown.Task) == shutdown.Task)
                listener.Stop();

            await serving;
        }
        finally
        {
            Console.CancelKeyPress -= cancel;
        }
    }

    /// <summary>Принимает и обрабатывает запросы до остановки прослушивания.</summary>
    private async Task ServeAsync(HttpListener listener)
    {
        while (listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (Exception exception) when (!listener.IsListening &&
                exception is HttpListenerException or InvalidOperationException)
            {
                break;
            }

            await HandleRequestAsync(context);
        }
    }

    /// <summary>Передаёт запрос в конвейер и завершает ответ даже при ошибке.</summary>
    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        try
        {
            var incoming = context.Request;
            var request = new RequestContext(incoming.HttpMethod, incoming.Url!.AbsolutePath,
                incoming.QueryString, incoming.Headers, incoming.InputStream)
            {
                IsSecureConnection = incoming.IsSecureConnection,
                ServerOrigin = incoming.Url.GetLeftPart(UriPartial.Authority)
            };
            var response = await _pipeline.HandleAsync(request);
            await ResponseWriter.WriteAsync(context.Response, response);
        }
        catch (Exception exception)
        {
            context.Response.Abort();
            await Console.Error.WriteLineAsync($"Ошибка обработки или отправки ответа: {exception}");
        }
    }
}
