namespace TaskList.Presentation.Middleware;

/// <summary>Помечает контроллер или действие, требующее входа.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizeAttribute : Attribute;
