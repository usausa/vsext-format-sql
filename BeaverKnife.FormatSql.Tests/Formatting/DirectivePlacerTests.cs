namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class DirectivePlacerTests
{
    [Theory]
    [InlineData("SELECT a\n/*% if (b) { */\n, c", "OwnLine")]
    [InlineData("SELECT a\n/*% if (b) { */ -- c\n, d", "OwnLine")]
    [InlineData("SELECT a\n/* b */ /*% if (c) { */ /* d */\n, e", "OwnLine")]
    [InlineData("SELECT a\n/*% if (b) { */ /*% if (c) { */\n, d", "OwnLine OwnLine")]
    [InlineData("SELECT a\n/*% if (b) { */ , c", "None")]
    [InlineData("SELECT a\n/* b */ /*% if (c) { */ , d", "None")]
    [InlineData("SELECT a /*% if (b) { */\n, c", "None")]
    [InlineData("SELECT a /*% if (b) { */\n/*% if (c) { */\n, d", "None OwnLine")]
    [InlineData("SELECT a /* b\n*/ /*% if (c) { */\n, d", "None")]
    [InlineData("SELECT a\n/*% } */;", "OwnLine")]
    [InlineData("SELECT (a\n/*% } */ /* b */ )", "OwnLine")]
    [InlineData("SELECT a\n/*% } */, b", "None")]
    [InlineData("SELECT a\n/*% } */", "OwnLine")]
    [InlineData("SELECT a /*% } */", "None")]
    [InlineData("/*% if (a) { */\nSELECT b", "OwnLine")]
    [InlineData("/*% if (a) { */ SELECT b", "None")]
    [InlineData("SELECT a; /*% if (b) { */\nSELECT c", "OwnLine")]
    [InlineData("SELECT a\n-- b\n, c", "")]
    public void DirectivesOfSeparateLinesAreFound(string source, string expected)
    {
        Assert.Equal(expected, Place(source, null));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "SELECT a/*% if (b) { */, c/*% } else { */, d/*% } */", "OwnLine OwnLine OwnLine")]
    [InlineData(LayoutMode.Always, "SELECT a\n/*% if (b) { */ , c\n/*% } */ FROM t", "OwnLine OwnLine")]
    [InlineData(LayoutMode.Preserve, "SELECT a/*% if (b) { */, c/*% } else { */, d/*% } */", "None None None")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/*% if (b) { */ , c\n/*% } else { */ , d\n/*% } */ FROM t", "None None OwnLine")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/*% if (b) { */\n, c/*% } */", "OwnLine None")]
    [InlineData(LayoutMode.Preserve, "SELECT a /*% if (b) { */\n, c /*% } */\n/*% } */ /*% } */ FROM t", "None None OwnLine OwnLine")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/*% if (b) { *//*% } */ FROM t", "None None")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/*% if (b) { */\n/*% } */ FROM t", "OwnLine OwnLine")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/* b */ /*% } */ FROM t", "None")]
    [InlineData(LayoutMode.Preserve, "/*% } */ SELECT a\n/*% } */", "OwnLine OwnLine")]
    [InlineData(LayoutMode.Preserve, "/*% if (a) { */ SELECT b\n/*% } */", "None OwnLine")]
    public void DirectivesFollowLayoutMode(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Place(source, FormatterOptions.Default with { BreakDirectives = mode }));
    }

    [Theory]
    [InlineData("SELECT a/*IF b*/, c/*END*/", "None None")]
    [InlineData("SELECT a/*IF b*/ , c/*END*/", "OwnLine OwnLine")]
    [InlineData("SELECT a/*IF b*/\n, c/*END*/", "OwnLine OwnLine")]
    [InlineData("SELECT a/*IF b*/, c/*ELSE*/, d/*END*/", "None None None")]
    [InlineData("SELECT a/*IF b*/, c/*ELSE*/ , d/*END*/", "None None None")]
    [InlineData("SELECT a/*IF b*/ c/*ELSE*/, d/*END*/", "OwnLine None OwnLine")]
    [InlineData("SELECT a/*IF b*/, c/*IF d*/+ e/*END*/ + f/*END*/", "None OwnLine OwnLine None")]
    [InlineData("SELECT a/*IF b*/ + c/*IF d*/, e/*END*/, f/*END*/", "OwnLine None None OwnLine")]
    [InlineData("SELECT a/*IF b*/, c\n/*END*/", "None OwnLine")]
    [InlineData("SELECT a/*IF b*/, c/*IF d*/ + e/*END*//*END*/", "None OwnLine OwnLine OwnLine")]
    [InlineData("SELECT a/*END*/, b/*ELSE*/, c", "OwnLine None")]
    [InlineData("SELECT a/*IF b*/", "OwnLine")]
    public void DirectivesOfPrefixCommasAreKept(string source, string expected)
    {
        Assert.Equal(expected, Place(source, FormatterOptions.Default with { DirectiveSyntax = DirectiveSyntax.S2Dao }));
    }

    private static string Place(string source, FormatterOptions? options)
    {
        var nesting = SyntaxSource.Read(source, options?.DirectiveSyntax ?? DirectiveSyntax.Accessor);
        var tokens = nesting.Tokens;
        var placements = new CommentPlacement[tokens.Length];
        foreach (var statement in StatementReader.Read(nesting, TestContext.Current.CancellationToken))
        {
            DirectivePlacer.PlaceSeparate(tokens.Span, statement, placements);
            if (options is not null)
            {
                DirectivePlacer.PlaceAll(tokens.Span, statement, options, placements);
            }
        }

        return String.Join(' ', placements.Where((_, i) => tokens.Span[i].Directive != DirectiveKind.None));
    }
}
