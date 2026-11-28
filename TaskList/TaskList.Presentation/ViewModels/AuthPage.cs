namespace TaskList.Presentation.ViewModels;

/// <summary>Передаёт сообщение об ошибке в форму входа или регистрации.</summary>
internal sealed record AuthPage(string Error = "")
{
    public bool HasError => Error.Length > 0;
}
