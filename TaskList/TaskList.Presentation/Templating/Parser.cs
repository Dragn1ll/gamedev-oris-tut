using System.Text.RegularExpressions;

namespace TaskList.Presentation.Templating;

/// <summary>Разбирает текст шаблона на вложенные блоки.</summary>
internal sealed class Parser
{
    private const string Name = @"[\p{L}_][\p{L}\p{Nd}_]*";
    private const string Path = Name + @"(?:\." + Name + ")*";

    // \G привязывает совпадение к текущей позиции разбора.
    private static readonly Regex Directive = new(@"\G@(if|foreach)\b");
    private static readonly Regex IfHeader = new(@"\G@if\s*\(\s*(?<path>" + Path + @")\s*\)\s*\{");
    private static readonly Regex ForHeader = new(@"\G@foreach\s*\(\s*var\s+(?<name>" + Name +
        @")\s+in\s+(?<path>" + Path + @")\s*\)\s*\{");
    private static readonly Regex ValueExpression = new(@"\G@(?<path>(?>" + Path + @"))(?!\.[\p{L}\p{Nd}_])");

    private readonly string _template;
    private int _position;

    /// <summary>Задаёт исходный текст для разбора.</summary>
    public Parser(string template) => _template = template;

    /// <summary>Читает части до конца шаблона или закрывающей скобки.</summary>
    public List<Part> ReadBlock(int? blockStart = null)
    {
        var parts = new List<Part>();
        while (_position < _template.Length && _template[_position] != '}')
            parts.Add(_template[_position] == '@' ? ReadExpression() : ReadText());

        if (_position == _template.Length)
        {
            if (blockStart is { } opening)
                throw HtmlTemplate.Error(opening, "для блока отсутствует закрывающая скобка «}»");

            return parts;
        }

        if (blockStart is null)
            throw HtmlTemplate.Error(_position, "лишняя закрывающая скобка «}»");

        _position++;
        return parts;
    }

    /// <summary>Читает обычный текст до следующего элемента шаблона.</summary>
    private Text ReadText()
    {
        var start = _position;
        while (_position < _template.Length && _template[_position] is not ('@' or '}'))
            _position++;

        return new Text(_template[start.._position]);
    }

    /// <summary>Разбирает подстановку или директиву.</summary>
    private Part ReadExpression()
    {
        var start = _position;
        var directive = Directive.Match(_template, _position).Groups[1].Value;
        return directive switch
        {
            "if" => ReadCondition(start),
            "foreach" => ReadLoop(start),
            _ => new Value(ReadMatch(ValueExpression, "после «@» ожидалось выражение").Groups["path"].Value, start)
        };
    }

    /// <summary>Читает выражение условия и его блок.</summary>
    private Condition ReadCondition(int start)
    {
        var header = ReadMatch(IfHeader, "ожидалось @if (выражение) { ... }");
        return new Condition(header.Groups["path"].Value, start, ReadBlock(start));
    }

    /// <summary>Читает переменную, коллекцию и блок цикла.</summary>
    private Loop ReadLoop(int start)
    {
        var header = ReadMatch(ForHeader, "ожидалось @foreach (var имя in выражение) { ... }");
        return new Loop(header.Groups["name"].Value, header.Groups["path"].Value, start, ReadBlock(start));
    }

    /// <summary>Проверяет синтаксис в текущей позиции и продвигает разбор.</summary>
    private Match ReadMatch(Regex pattern, string errorMessage)
    {
        var match = pattern.Match(_template, _position);
        if (!match.Success)
            throw HtmlTemplate.Error(_position, errorMessage);

        _position += match.Length;
        return match;
    }
}
