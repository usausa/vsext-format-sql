namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct ParenthesisInserter
{
    private const string Open = "(";

    private const string Close = ")";

    private readonly SqlNesting nesting;

    private readonly SqlQueries queries;

    private readonly ScriptLayout layout;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ConditionReader conditions;

    private readonly bool needsOr;

    private readonly List<TextRange> ranges = [];

    private ParenthesisInserter(SqlNesting nesting, ScriptLayout layout, bool needsOr)
    {
        this.nesting = nesting;
        this.layout = layout;
        this.needsOr = needsOr;
        queries = new SqlQueries(nesting);
        tokens = nesting.Tokens.Span;
        conditions = new ConditionReader(nesting, layout.Roles);
    }

    public static List<TextEdit> CreateEdits(SqlNesting nesting, ScriptLayout layout, ConditionParentheses mode, CancellationToken cancellationToken)
    {
        if (mode == ConditionParentheses.Never)
        {
            return [];
        }

        var inserter = new ParenthesisInserter(nesting, layout, mode == ConditionParentheses.IfOr);
        var kept = 0;
        foreach (var statement in StatementReader.Read(nesting, cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (statement.BodyStart == statement.End)
            {
                continue;
            }

            if ((kept < layout.KeptStatements.Count) && (layout.KeptStatements[kept].BodyStart == statement.BodyStart))
            {
                kept++;
                continue;
            }

            inserter.ReadStatement(statement);
        }

        return inserter.CreateEdits();
    }

    public static bool IsValid(SqlNesting nesting, List<TextEdit> edits, SqlNesting inserted, ScriptLayout insertedLayout, HashSet<int> keptOffsets)
    {
        var tokens = nesting.Tokens.Span;
        var insertedTokens = inserted.Tokens.Span;
        if (insertedTokens.Length != tokens.Length + edits.Count)
        {
            return false;
        }

        var kept = insertedLayout.KeptStatements;
        var statement = 0;
        var index = 0;
        var added = 0;
        for (var i = 0; i < insertedTokens.Length; i++)
        {
            var token = insertedTokens[i];
            if ((added < edits.Count) && (token.Range.Offset == edits[added].Offset + added))
            {
                while ((statement < kept.Count) && (kept[statement].End <= i))
                {
                    statement++;
                }

                if ((statement < kept.Count) && (kept[statement].BodyStart <= i))
                {
                    keptOffsets.Add(GetSourceOffset(edits, insertedTokens[kept[statement].BodyStart].Range.Offset));
                }

                added++;
            }
            else if ((index == tokens.Length) || !IsSame(tokens[index], token, added))
            {
                return false;
            }
            else
            {
                index++;
            }
        }

        return true;
    }

    public static HashSet<int> GetInsertedOffsets(List<TextEdit> edits, HashSet<int> offsets)
    {
        var inserted = new HashSet<int>(offsets.Count);
        foreach (var offset in offsets)
        {
            var count = 0;
            while ((count < edits.Count) && (edits[count].Offset <= offset))
            {
                count++;
            }

            inserted.Add(offset + count);
        }

        return inserted;
    }

    private static int GetSourceOffset(List<TextEdit> edits, int insertedOffset)
    {
        var count = 0;
        while ((count < edits.Count) && (edits[count].Offset + count < insertedOffset))
        {
            count++;
        }

        return insertedOffset - count;
    }

    private static bool IsSame(SqlToken token, SqlToken inserted, int shift) =>
        (token.Kind == inserted.Kind) &&
        (token.Range.Offset + shift == inserted.Range.Offset) &&
        (token.Range.Length == inserted.Range.Length) &&
        (token.IsSampleValue == inserted.IsSampleValue);

    private List<TextEdit> CreateEdits()
    {
        var edits = new List<TextEdit>(ranges.Count * 2);
        foreach (var range in ranges)
        {
            edits.Add(new TextEdit(range.Offset, 0, Open));
            edits.Add(new TextEdit(range.End, 0, Close));
        }

        edits.Sort(static (x, y) => x.Offset.CompareTo(y.Offset));
        return edits;
    }

    private void ReadStatement(SqlStatement statement)
    {
        queries.Read(statement);
        ReadClauses(queries.Statement);
        for (var i = statement.BodyStart; i < statement.End; i++)
        {
            if ((nesting.GetPartner(i) is not { } close) || (close < i))
            {
                continue;
            }

            if (queries.Find(i) is { } query)
            {
                ReadClauses(query);
            }
            else
            {
                ReadRange(i + 1, layout.Groups[i].HasFlag(GroupTraits.Condition) ? i + 1 : null, close);
            }
        }
    }

    private void ReadClauses(SqlQuery query)
    {
        foreach (var clause in queries.GetClauses(query))
        {
            if (clause.Kind != SqlClauseKind.Action)
            {
                ReadRange(clause.Start, clause.Kind == SqlClauseKind.Condition ? clause.BodyStart : null, clause.End);
            }
        }
    }

    private void ReadRange(int start, int? condition, int end)
    {
        var head = condition;
        for (var i = condition ?? start; i < end; i = nesting.GetNext(i))
        {
            if (tokens[i].Kind == SqlTokenKind.Comma)
            {
                head = null;
            }
            else if (IsConditionEnd(i))
            {
                ReadConditions(head, i);
                head = null;
            }
            else if (IsConditionStart(i))
            {
                ReadConditions(head, i);
                head = i + 1;
            }
        }

        ReadConditions(head, end);
    }

    private bool IsConditionStart(int index) =>
        layout.Roles[index].HasFlag(SqlTokenRoles.Keyword) &&
        (tokens[index].Keyword is SqlKeyword.Having or SqlKeyword.On or SqlKeyword.When or SqlKeyword.Where);

    private bool IsConditionEnd(int index) => layout.Roles[index].HasFlag(SqlTokenRoles.Keyword) && (tokens[index].Keyword is SqlKeyword.Do or SqlKeyword.Then);

    private void ReadConditions(int? head, int end)
    {
        if ((head is not { } start) || !HasOperator(start, end))
        {
            return;
        }

        var operators = default(LogicalOperatorReader);
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            if (operators.Read(tokens[i].Keyword))
            {
                AddRange(start, i);
                start = i + 1;
            }
        }

        AddRange(start, end);
    }

    private bool HasOperator(int start, int end)
    {
        var operators = default(LogicalOperatorReader);
        var hasOperator = false;
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            if (tokens[i].Kind == SqlTokenKind.ExcludedRange)
            {
                return false;
            }

            hasOperator |= operators.Read(tokens[i].Keyword) && (!needsOr || (tokens[i].Keyword == SqlKeyword.Or));
        }

        return hasOperator;
    }

    private void AddRange(int start, int end)
    {
        if (conditions.FindUnclosed(start, end) is { } range)
        {
            ranges.Add(range);
        }
    }
}
