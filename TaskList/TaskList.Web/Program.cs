using TaskList.Application;
using TaskList.Infrastructure;
using TaskList.Presentation;
using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;
using TaskList.Web;

var repository = new InMemoryTaskRepository();
var service = new TaskService(repository);
var router = new Router(new ActionResultExecutor());
router.Register(new HomeController());
router.Register(new TasksController(service));
var pipeline = new RequestPipeline(router.DispatchAsync);

string prefix = Environment.GetEnvironmentVariable("TASKLIST_HTTP_PREFIX") ?? "http://localhost:8080/";
var host = new HttpListenerHost(pipeline);
await host.RunAsync(prefix);
