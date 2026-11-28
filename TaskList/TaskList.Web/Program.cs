using TaskList.Application.Services;
using TaskList.Infrastructure.Data.Repositories;
using TaskList.Presentation.Authentication;
using TaskList.Presentation.Controllers;
using TaskList.Presentation.Http;
using TaskList.Presentation.Middleware;
using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;
using TaskList.Web.Configuration;
using TaskList.Web.Hosting;

WebSettings settings;
try
{
    settings = await WebSettings.LoadAsync();
}
catch (InvalidDataException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

await using var repository = new TaskItemRepository(settings.ConnectionString);
await using var users = new UserRepository(settings.ConnectionString);
var service = new TaskService(repository);
var sessions = new SessionStore(TimeProvider.System);
var router = new Router(new ActionResultExecutor());
router.Register(new HomeController());
router.Register(new TasksController(service));
router.Register(new AuthController(new AuthenticationService(users), sessions));
var authorization = new AuthorizationMiddleware(sessions, router);
var pipeline = new RequestPipeline(request => (request.Method, request.Path) == ("GET", "/styles/tasklist.css")
    ? ReadStylesheetAsync()
    : authorization.HandleAsync(request));

var host = new HttpListenerHost(pipeline);
await host.RunAsync(settings.HttpPrefix);
return 0;

static async Task<HttpResponse> ReadStylesheetAsync()
{
    var path = Path.Combine(AppContext.BaseDirectory, "Styles", "tasklist.css");
    var css = await File.ReadAllTextAsync(path);
    return new HttpResponse(200, new Dictionary<string, string> { ["Content-Type"] = "text/css; charset=utf-8" }, css);
}
