namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class DirectiveSyntaxTests
{
    [Theory]
    [InlineData("SELECT a FROM t [if]WHERE b = [id]1[end]", "SELECT a FROM t [if]WHERE b = [id]1[end]")]
    [InlineData("SELECT a\nFROM t [if]WHERE b = [id]1[elseif]WHERE b=2[else]WHERE b=3[end] ORDER BY [name]c", "SELECT a\nFROM t\n[if]\nWHERE b = [id]1\n[elseif]\nWHERE b = 2\n[else]\nWHERE b = 3\n[end]\nORDER BY [name]c")]
    [InlineData("SELECT a\nFROM t WHERE 1=1 [for] AND b<>[id]1 [end]", "SELECT a\nFROM t\nWHERE\n    1 = 1\n[for]\n    AND b <> [id]1\n[end]")]
    [InlineData("UPDATE t\nSET [if]a = [id]'b' ,[end] c = 1 [if] , d = [id]2[end]", "UPDATE t\nSET\n[if]\n    a = [id]'b',\n[end]\n    c = 1\n[if]\n    , d = [id]2\n[end]")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN ([for][id]1,[end]0)", "SELECT a\nFROM t\nWHERE b IN (\n[for]\n    [id]1,\n[end]\n    0\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN [id](1,2) [if] -- c\nAND d = 1[end] /* e */", "SELECT a\nFROM t\nWHERE\n    b IN [id](1, 2)\n[if] -- c\n    AND d = 1\n[end] /* e */")]
    [InlineData("  [if]\n  DELETE  FROM t;\n  [else]\n  DELETE  FROM u;\n  [end]", "[if]\nDELETE FROM t;\n[else]\nDELETE FROM u;\n[end]")]
    public void SyntaxesHaveSameLayout(string source, string expected)
    {
        AssertLayout(source, expected, FormatterOptions.Default);
    }

    [Theory]
    [InlineData("SELECT a\nFROM t WHERE b = 1 [if] AND c = [id]1 [else] AND c = 2 [end]", "SELECT a\nFROM t\nWHERE\n    b = 1\n    [if] AND c = [id]1\n    [else] AND c = 2 [end]")]
    [InlineData("SELECT a\nFROM t [if]WHERE b = 1\n[if]\nAND c = [id]1[end]\n[end]", "SELECT a\nFROM t\n[if]WHERE\n    b = 1\n    [if]\n    AND c = [id]1[end]\n[end]")]
    public void SyntaxesHaveSameLayoutWithInlineDirectives(string source, string expected)
    {
        AssertLayout(source, expected, FormatterOptions.Default with { BreakDirectives = LayoutMode.Preserve, IndentDirectives = true });
    }

    [Theory]
    [InlineData(DirectiveSyntax.Accessor, "/*IF b*/, c/*END*/", "a/*IF b*/,\n    c/*END*/")]
    [InlineData(DirectiveSyntax.Accessor, "/*%if b */, c/*%end*/", "a\n/*%if b */\n    , c\n/*%end*/")]
    [InlineData(DirectiveSyntax.Doma, "/*% if (b) { */, c/*% } */", "a\n/*% if (b) { */\n    , c/*% } */")]
    [InlineData(DirectiveSyntax.S2Dao, "/*% if (b) { */, c/*% } */", "a/*% if (b) { */,\n    c/*% } */")]
    public void OtherSyntaxesAreNotRead(DirectiveSyntax syntax, string source, string expected)
    {
        Assert.Equal($"SELECT\n    {expected}\nFROM t", FormattingSource.Format($"SELECT a{source}\nFROM t", FormatterOptions.Default with { DirectiveSyntax = syntax }));
    }

    private static void AssertLayout(string source, string expected, FormatterOptions options)
    {
        foreach (var syntax in Enum.GetValues<DirectiveSyntax>())
        {
            Assert.Equal(Write(expected, syntax), FormattingSource.Format(Write(source, syntax), options with { DirectiveSyntax = syntax }));
        }
    }

    private static string Write(string text, DirectiveSyntax syntax) => syntax switch
    {
        DirectiveSyntax.Doma => Write(text, "/*%if a */", "/*%elseif b */", "/*%else*/", "/*%for a : b */", "/*%end*/", "/* id */", "/*# name */"),
        DirectiveSyntax.S2Dao => Write(text, "/*IF a*/", "/*ELIF b*/", "/*ELSE*/", "/*FOR a*/", "/*END*/", "/*id*/", "/*$name*/"),
        _ => Write(text, "/*% if (a) { */", "/*% } else if (b) { */", "/*% } else { */", "/*% foreach (var a in b) { */", "/*% } */", "/*@ id */", "/*# name */")
    };

    private static string Write(string text, string start, string otherwiseIf, string otherwise, string loop, string end, string id, string name) => text
        .Replace("[if]", start, StringComparison.Ordinal)
        .Replace("[elseif]", otherwiseIf, StringComparison.Ordinal)
        .Replace("[else]", otherwise, StringComparison.Ordinal)
        .Replace("[for]", loop, StringComparison.Ordinal)
        .Replace("[end]", end, StringComparison.Ordinal)
        .Replace("[id]", id, StringComparison.Ordinal)
        .Replace("[name]", name, StringComparison.Ordinal);
}
