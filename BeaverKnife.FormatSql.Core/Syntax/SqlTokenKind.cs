namespace BeaverKnife.FormatSql.Core.Syntax;

public enum SqlTokenKind
{
    Word,
    Name,
    Variable,
    Number,
    StringLiteral,
    Operator,
    Comma,
    Semicolon,
    OpenParenthesis,
    CloseParenthesis,
    LineComment,
    BlockComment,
    ExcludedRange,
    ToolLine
}
