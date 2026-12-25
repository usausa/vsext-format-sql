namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Globalization;

using BeaverKnife.FormatSql.Core.Diagnostics;

public ref struct NestingReader
{
    public const int MaxDepth = 256;

    private const int CancellationInterval = 1024;

    private readonly string source;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly int[] distances;

    private readonly Dictionary<int, int> blocks = [];

    private readonly Stack<int> opened = new();

    private int depth;

    private NestingReader(string source, ReadOnlySpan<SqlToken> tokens)
    {
        this.source = source;
        this.tokens = tokens;
        distances = new int[tokens.Length];
    }

    public static SqlNestingResult Read(string source, ReadOnlyMemory<SqlToken> tokens, CancellationToken cancellationToken)
    {
        var reader = new NestingReader(source, tokens.Span);
        var diagnostic = reader.Read(cancellationToken);
        return new SqlNestingResult(new SqlNesting(source, tokens, reader.distances, reader.blocks), diagnostic);
    }

    private Diagnostic? Read(CancellationToken cancellationToken)
    {
        for (var i = 0; i < tokens.Length; i++)
        {
            if ((i % CancellationInterval) == 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            switch (tokens[i].Kind)
            {
                case SqlTokenKind.OpenParenthesis:
                    Open(i);
                    break;
                case SqlTokenKind.CloseParenthesis:
                    if (!FindOpenParenthesis())
                    {
                        return Create(DiagnosticCodes.InvalidStructure, "Unexpected character ')'.", i);
                    }

                    Pair(i);
                    break;
                case SqlTokenKind.Semicolon:
                    DropCases();
                    break;
                case SqlTokenKind.ToolLine:
                    opened.Clear();
                    depth = 0;
                    break;
                case SqlTokenKind.Word:
                    ReadWord(i);
                    break;
            }

            if (depth > MaxDepth)
            {
                return Create(DiagnosticCodes.LimitExceeded, String.Format(CultureInfo.InvariantCulture, "Nesting depth exceeds {0} levels.", MaxDepth), i);
            }
        }

        return FindOpenParenthesis() ? Create(DiagnosticCodes.InvalidStructure, "The parenthesis is not closed.", opened.Peek()) : null;
    }

    private void Open(int index)
    {
        opened.Push(index);
        depth++;
    }

    private readonly bool IsOpened(SqlKeyword keyword) => opened.TryPeek(out var index) && (tokens[index].Keyword == keyword);

    private bool FindOpenParenthesis()
    {
        while (opened.TryPeek(out var index) && (tokens[index].Kind != SqlTokenKind.OpenParenthesis))
        {
            Drop();
        }

        return opened.Count > 0;
    }

    private void Drop()
    {
        if (tokens[opened.Pop()].Keyword != SqlKeyword.Begin)
        {
            depth--;
        }
    }

    private void Pair(int index)
    {
        var open = opened.Peek();
        distances[open] = index - open;
        distances[index] = open - index;
        Drop();
    }

    private void DropCases()
    {
        while (IsOpened(SqlKeyword.Case))
        {
            Drop();
        }
    }

    private void ReadWord(int index)
    {
        switch (tokens[index].Keyword)
        {
            case SqlKeyword.Case:
                Open(index);
                break;
            case SqlKeyword.Begin when IsBlock(index):
                opened.Push(index);
                break;
            case SqlKeyword.End when IsOpened(SqlKeyword.Case) && !OperandPosition.IsExpected(tokens[..index]):
                Pair(index);
                break;
            case SqlKeyword.End when IsOpened(SqlKeyword.Begin) && !IsStatementEnd(index) && !OperandPosition.IsExpected(tokens[..index]):
                blocks.Add(opened.Pop(), index);
                break;
        }
    }

    private readonly bool IsBlock(int index)
    {
        var next = SqlTokens.FindCode(tokens, index + 1);
        return (next < tokens.Length) &&
            (tokens[next].Kind != SqlTokenKind.Semicolon) &&
            (tokens[next].Keyword is not (SqlKeyword.Tran or SqlKeyword.Transaction or SqlKeyword.Work or SqlKeyword.Distributed or SqlKeyword.Deferred or SqlKeyword.Immediate or SqlKeyword.Exclusive));
    }

    private readonly bool IsStatementEnd(int index)
    {
        var next = SqlTokens.FindCode(tokens, index + 1);
        return (next < tokens.Length) &&
            (tokens[next].LineBreaks == 0) &&
            (tokens[next].Keyword is SqlKeyword.If or SqlKeyword.Loop or SqlKeyword.While or SqlKeyword.Repeat or SqlKeyword.For or SqlKeyword.Case);
    }

    private readonly Diagnostic Create(string code, string message, int index) => SyntaxDiagnostic.Create(source, code, message, tokens[index].Range.Offset);
}
