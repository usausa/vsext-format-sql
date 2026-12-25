namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Buffers;
using System.Collections.Frozen;

internal static class ToolLineReader
{
    private const string Spaces = " \t";

    private const string LineSpaces = " \t\r\n";

    private const string BatchSeparator = "GO";

    private const string ShellCommand = "!!";

    private const string ExitCommand = "exit";

    private const string CopyCommand = "\\copy";

    private const string DelimiterCommand = "DELIMITER";

    private const string DataEnd = "\\.";

    private static readonly SearchValues<char> Letters = SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> Commands = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "ed",
        ExitCommand,
        "help",
        "list",
        "listvar",
        "quit",
        "reset",
        "serverlist").GetAlternateLookup<ReadOnlySpan<char>>();

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> ArgumentCommands = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        "connect",
        "error",
        "on",
        "out",
        "perftrace",
        "r",
        "setvar",
        "xml").GetAlternateLookup<ReadOnlySpan<char>>();

    public static int Read(string source, int start, ReadOnlySpan<SqlToken> tokens) => source[start] switch
    {
        'G' or 'g' => ReadBatchSeparator(source, start),
        '/' => GetLine(source, start).Length == 1 ? start + 1 : start,
        ':' or '!' => ReadCommand(source, start, tokens),
        '\\' => ReadMetaCommand(source, start),
        'D' or 'd' => ReadDelimiter(source, start, tokens),
        _ => start
    };

    public static bool IsBatchEnd(string source, SqlToken token) => (token.Kind == SqlTokenKind.ToolLine) && (source[token.Range.Offset] is 'G' or 'g' or '/');

    public static bool IsBeforeData(ReadOnlySpan<SqlToken> statement)
    {
        if (SqlTokens.GetKeyword(statement, SqlTokens.FindCode(statement, 0)) != SqlKeyword.Copy)
        {
            return false;
        }

        for (var i = 1; i < statement.Length; i++)
        {
            if ((statement[i].Keyword == SqlKeyword.Stdin) && (SqlTokens.GetKeyword(statement, SqlTokens.FindLastCode(statement[..i])) == SqlKeyword.From))
            {
                return true;
            }
        }

        return false;
    }

    public static int FindDataEnd(string source, int start)
    {
        var index = start;
        while (true)
        {
            var offset = source.AsSpan(index).IndexOf(DataEnd, StringComparison.Ordinal);
            if (offset < 0)
            {
                return source.Length;
            }

            index += offset + DataEnd.Length;
            if (IsDataEnd(source, index - DataEnd.Length))
            {
                return index;
            }
        }
    }

    public static bool IsOpenData(string source, ReadOnlySpan<SqlToken> tokens)
    {
        var range = tokens[^1].Range;
        return (tokens[^1].Kind == SqlTokenKind.ToolLine) &&
            (range.End == source.Length) &&
            (IsCopyCommand(GetLine(source, range.Offset)) || IsBehindCopy(tokens[..^1])) &&
            !(source.EndsWith(DataEnd, StringComparison.Ordinal) && IsDataEnd(source, source.Length - DataEnd.Length));
    }

    private static bool IsDataEnd(string source, int start) => (source[start - 1] is '\r' or '\n') && (GetLine(source, start).Length == DataEnd.Length);

    private static bool IsBehindCopy(ReadOnlySpan<SqlToken> tokens)
    {
        var last = SqlTokens.FindLastCode(tokens);
        return (last >= 0) && tokens[last].IsBeforeData;
    }

    private static int ReadBatchSeparator(string source, int start)
    {
        var line = GetLine(source, start);
        if (!line.StartsWith(BatchSeparator, StringComparison.OrdinalIgnoreCase))
        {
            return start;
        }

        var rest = line[BatchSeparator.Length..];
        var count = rest.TrimStart(Spaces);
        if (count.Length < rest.Length)
        {
            rest = count.TrimStart("0123456789");
        }

        var behind = rest.TrimStart(Spaces);
        return behind.IsEmpty || behind.StartsWith("--", StringComparison.Ordinal) || behind.StartsWith("/*", StringComparison.Ordinal)
            ? start + line[..^rest.Length].TrimEnd(Spaces).Length
            : start;
    }

    private static int ReadCommand(string source, int start, ReadOnlySpan<SqlToken> tokens)
    {
        var line = GetLine(source, start);
        return IsCommand(line) && !OperandPosition.IsExpected(tokens) ? start + line.Length : start;
    }

    private static bool IsCommand(ReadOnlySpan<char> line)
    {
        var text = line[0] == ':' ? line[1..] : line;
        if (text.StartsWith(ShellCommand, StringComparison.Ordinal))
        {
            return true;
        }

        var length = text.IndexOfAnyExcept(Letters);
        if (length < 0)
        {
            return Commands.Contains(text);
        }

        var argument = text[length..].TrimStart(Spaces);
        return text[..length].Equals(ExitCommand, StringComparison.OrdinalIgnoreCase)
            ? argument[0] == '('
            : (text[length] is ' ' or '\t') && (argument[0] is not (':' or '=')) && ArgumentCommands.Contains(text[..length]);
    }

    private static int ReadMetaCommand(string source, int start)
    {
        var line = GetLine(source, start);
        var end = start + line.Length;
        return IsCopyCommand(line) ? FindDataEnd(source, end) : end;
    }

    private static bool IsCopyCommand(ReadOnlySpan<char> line) => line.StartsWith(CopyCommand, StringComparison.Ordinal) && IsFromStandardInput(line);

    private static bool IsFromStandardInput(ReadOnlySpan<char> line)
    {
        var isSource = false;
        foreach (var range in line.SplitAny(Spaces))
        {
            var word = line[range];
            if (isSource && word.Equals("STDIN", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            isSource = word.IsEmpty ? isSource : word.Equals("FROM", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    private static int ReadDelimiter(string source, int start, ReadOnlySpan<SqlToken> tokens)
    {
        var line = GetLine(source, start);
        var delimiter = GetDelimiter(line);
        if (delimiter.IsEmpty || !IsStatementStart(tokens))
        {
            return start;
        }

        var end = start + line.Length;
        while (delimiter is not ";")
        {
            var next = source.AsSpan(end).IndexOfAny('\r', '\n');
            if (next < 0)
            {
                return start + source.AsSpan(start).TrimEnd(LineSpaces).Length;
            }

            end += next + 1;
            line = GetLine(source, end);
            end += line.Length;
            delimiter = GetDelimiter(line.TrimStart(Spaces));
        }

        return end;
    }

    private static ReadOnlySpan<char> GetDelimiter(ReadOnlySpan<char> line) =>
        line.StartsWith(DelimiterCommand, StringComparison.OrdinalIgnoreCase) && (line.Length > DelimiterCommand.Length) && (line[DelimiterCommand.Length] is ' ' or '\t')
            ? line[DelimiterCommand.Length..].TrimStart(Spaces)
            : [];

    private static bool IsStatementStart(ReadOnlySpan<SqlToken> tokens)
    {
        var last = SqlTokens.FindLastCode(tokens);
        return (last < 0) || (tokens[last].Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine);
    }

    private static ReadOnlySpan<char> GetLine(string source, int start)
    {
        var text = source.AsSpan(start);
        var length = text.IndexOfAny('\r', '\n');
        return (length < 0 ? text : text[..length]).TrimEnd(Spaces);
    }
}
