using System.Collections;
using System.Net;
using System.Reflection;
using System.Text;

namespace TaskList.Presentation.Templating;

/// <summary>Подставляет данные и выполняет директивы HTML-шаблона.</summary>
internal static class HtmlTemplate
{
    /// <summary>Формирует HTML из шаблона и модели.</summary>
    public static string Render(string template, object model)
    {
        var document = new Parser(template).ReadBlock();
        var html = new StringBuilder();
        var modelScope = new Scope("Model", model, null);
        RenderBlock(document, modelScope, html);
        return html.ToString();
    }

    /// <summary>Выводит части блока в текущей области видимости.</summary>
    private static void RenderBlock(List<Part> parts, Scope scope, StringBuilder html)
    {
        foreach (var part in parts)
        {
            switch (part)
            {
                case Text text:
                    html.Append(text.Content);
                    break;
                case Value substitution:
                    var value = ReadPropertyPath(substitution.Expression, scope, substitution.Position);
                    html.Append(WebUtility.HtmlEncode(value?.ToString()));
                    break;
                case Condition condition:
                    if (ReadPropertyPath(condition.Expression, scope, condition.Position) is not bool shouldRender)
                        throw Error(condition.Position, $"условие «{condition.Expression}» должно иметь тип bool");

                    if (shouldRender)
                        RenderBlock(condition.Body, scope, html);
                    break;
                case Loop loop:
                    if (ReadPropertyPath(loop.Expression, scope, loop.Position) is not IEnumerable items || items is string)
                        throw Error(loop.Position, $"выражение «{loop.Expression}» должно возвращать коллекцию");

                    foreach (var item in items)
                    {
                        var itemScope = new Scope(loop.Variable, item, scope);
                        RenderBlock(loop.Body, itemScope, html);
                    }
                    break;
            }
        }
    }

    /// <summary>Читает свойства модели или переменной цикла.</summary>
    private static object? ReadPropertyPath(string expression, Scope scope, int position)
    {
        var path = expression.Split('.');
        var variable = scope;
        while (variable is not null && variable.Name != path[0])
            variable = variable.Parent;

        if (variable is null)
            throw Error(position, $"неизвестная переменная «{path[0]}»");

        var value = variable.Value;
        foreach (var propertyName in path.Skip(1))
        {
            var property = value?.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property?.GetMethod is not { IsPublic: true } || property.GetIndexParameters().Length != 0)
                throw Error(position, $"не удалось прочитать свойство «{propertyName}» в выражении «{expression}»");

            value = property.GetValue(value);
        }

        return value;
    }

    /// <summary>Указывает позицию ошибки в шаблоне.</summary>
    internal static FormatException Error(int position, string message) =>
        new($"Ошибка шаблона в позиции {position + 1}: {message}.");
}
