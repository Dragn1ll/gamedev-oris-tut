using TaskList.Application.Services;
using TaskList.Infrastructure.Data.Repositories;
using TaskList.Presentation.Controllers;
using TaskList.Presentation.Middleware;
using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;
using TaskList.Web.Hosting;

var repository = new InMemoryTaskRepository();
var service = new TaskService(repository);
var router = new Router(new ActionResultExecutor());
router.Register(new HomeController());
router.Register(new TasksController(service));
var pipeline = new RequestPipeline(router.DispatchAsync);

var prefix = Environment.GetEnvironmentVariable("TASKLIST_HTTP_PREFIX") ?? "http://localhost:8080/";
var host = new HttpListenerHost(pipeline);
await host.RunAsync(prefix);
