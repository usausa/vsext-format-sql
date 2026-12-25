namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

public sealed class CommentPlacerTests
{
    [Theory]
    [InlineData("SELECT a\n-- b\n, c", "OwnLine")]
    [InlineData("SELECT a\n/* b */\n, c", "OwnLine")]
    [InlineData("SELECT a\n/* b */ /* c */\n, d", "OwnLine Previous")]
    [InlineData("SELECT a\n/* b */ -- c\n, d", "OwnLine Previous")]
    [InlineData("SELECT a\n-- b\n-- c", "OwnLine OwnLine")]
    [InlineData("SELECT a\n/* b */\n/* c */\n, d", "OwnLine OwnLine")]
    [InlineData("SELECT a\n/* b */", "OwnLine")]
    public void SeparateLines(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a -- b\n, c", "LineEnd")]
    [InlineData("SELECT a, -- b\nc", "LineEnd")]
    [InlineData("SELECT a /* b */ -- c\n, d", "LineEnd Previous")]
    [InlineData("SELECT a, /* b */\nc", "LineEnd")]
    [InlineData("SELECT a, /* b */ /* c */\nd", "LineEnd Previous")]
    [InlineData("SELECT a /* b */\n, c", "Previous")]
    [InlineData("SELECT a /* b */", "Previous")]
    public void LineEnds(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a\n/* b */ , c", "Next")]
    [InlineData("SELECT a, /* b */ c", "Next")]
    [InlineData("SELECT f(/* a */ b)", "Next")]
    [InlineData("SELECT a + /* b */c", "Next")]
    [InlineData("SELECT a + /* b *//* c */d", "Next Next")]
    [InlineData("SELECT a, /* b */ /* c */ d", "Next Next")]
    public void CommentsMoveWithNextToken(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a /* b */ + c", "Previous")]
    [InlineData("SELECT a /* b */, c", "Previous")]
    [InlineData("SELECT f(a /* b */)", "Previous")]
    [InlineData("SELECT f(/* a */)", "Previous")]
    [InlineData("SELECT a + /* b */ /* c */d", "Previous Next")]
    [InlineData("SELECT a /* b *//* c */ + d", "Previous Previous")]
    public void CommentsStayBehindPreviousToken(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a, /* @formatter:off */ b  ,  c /* @formatter:on */ d", "Next Next")]
    [InlineData("SELECT a /* @formatter:off */ , b /* @formatter:on */+ c", "Next Next")]
    [InlineData("SELECT a /* @formatter:off */ , b /* @formatter:on */ + c", "Previous Previous")]
    [InlineData("SELECT a, -- @formatter:off\n  b\n-- @formatter:on\n c", "LineEnd OwnLine")]
    [InlineData("SELECT a,\n-- @formatter:off\n  b,\n-- @formatter:on\n c", "OwnLine OwnLine")]
    public void ExcludedRangesAreComments(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a /*% if (b) { */ , c", "Next")]
    [InlineData("SELECT a /*% } else { */ , b", "Next")]
    [InlineData("SELECT a /*% var b = 1; */ , c", "Next")]
    [InlineData("SELECT a /*% if (b) { */\n, c", "Next")]
    [InlineData("SELECT a\n/*% } */ , b", "Next")]
    [InlineData("/*% } */ SELECT a", "Next")]
    [InlineData("SELECT a\n-- b\n/*% } */ , c", "OwnLine Next")]
    [InlineData("SELECT a /*% if (b) { */ /*% } */ , c", "Next Next")]
    [InlineData("SELECT a /*% if (b) { */ /* c */ , d", "Next Next")]
    [InlineData("SELECT a /*% if (b) { */ /* c */\n, d", "Next Next")]
    [InlineData("SELECT a /*% if (b) { */\n/* c */ , d", "Next Next")]
    public void InlineDirectivesMoveWithNextToken(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a /*% } */ , b", "Previous")]
    [InlineData("SELECT a /*% } */\n, b", "Previous")]
    [InlineData("SELECT a, /*% } */ b", "Previous")]
    [InlineData("SELECT (/*% } */ a)", "Previous")]
    [InlineData("SELECT a /*% } */ /*% } */ , b", "Previous Previous")]
    [InlineData("SELECT a /* b */ /*% } */ , c", "Previous Previous")]
    [InlineData("SELECT a /*% } */ /* b */\n, c", "Previous Previous")]
    [InlineData("SELECT a /*% } */ /*% if (b) { */ , c", "Previous Next")]
    public void InlineCloseDirectivesStayBehindPreviousToken(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a /*% if (b) { */ -- c\n, d", "LineEnd Previous")]
    [InlineData("SELECT a /*% if (b) { */ /* c */ -- d\n, e", "LineEnd Previous Previous")]
    [InlineData("SELECT a /*% if (b) { */\n-- c\n, d", "LineEnd OwnLine")]
    [InlineData("SELECT a\n/*% if (b) { */\n-- c\n, d", "OwnLine OwnLine")]
    [InlineData("SELECT a /*% } */ -- b\n, c", "Previous LineEnd")]
    [InlineData("SELECT (a /*% if (b) { */)", "LineEnd")]
    [InlineData("SELECT a /*% if (b) { */", "LineEnd")]
    [InlineData("SELECT a# /*% if (b) { */\n, c", "LineEnd")]
    [InlineData("SELECT a# /* b */ /*% if (c) { */\n, d", "Previous LineEnd")]
    [InlineData("SELECT a# /*% if (b) { */ /* c */\n, d", "LineEnd Previous")]
    [InlineData("SELECT a /*% if (b) { */ /* c */\n, d", "Next Next")]
    [InlineData("SELECT a /* b */ /*% if (c) { */\n, d", "Previous Next")]
    public void InlineDirectivesAreSeparatedAtLineEnd(string source, string expected)
    {
        Assert.Equal(expected, Place(source));
    }

    [Theory]
    [InlineData("SELECT a /*% if (b) { */\n/*% } */ , c", "LineEnd OwnLine")]
    [InlineData("SELECT a /*% if (b) { */ /*% if (c) { */\n/*% } */ , d", "LineEnd Previous OwnLine")]
    [InlineData("SELECT a, /* b */\n/*% } */ c", "LineEnd OwnLine")]
    [InlineData("SELECT a /* b */\n/*% } */, c", "Previous OwnLine")]
    [InlineData("SELECT a\n/*% } */ /* b */ , c", "OwnLine Next")]
    [InlineData("SELECT a\n/*% } */ /* b */\n, c", "OwnLine Previous")]
    [InlineData("SELECT a\n/*% } */ /*% } */ , b", "OwnLine Next")]
    [InlineData("SELECT a\n/*% } */ /*% } else { */", "OwnLine OwnLine")]
    [InlineData("SELECT (a\n/*% } */ /* b */ /*% } else { */ /*% } else { */)", "OwnLine OwnLine OwnLine OwnLine")]
    [InlineData("SELECT a\n/*% } */ /*% } else { */ /* b */ -- c\n, d", "OwnLine OwnLine Previous Previous")]
    [InlineData("SELECT a\n/*% } */ /*% if (b) { */\n/*% } */ , c", "OwnLine OwnLine OwnLine")]
    [InlineData("SELECT a\n/* b */ /*% if (c) { */ /*% if (d) { */\n/*% } */ , e", "OwnLine OwnLine OwnLine OwnLine")]
    public void CommentsNextToSeparateDirectivesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Place(source, static x => (x.Directive == DirectiveKind.Close) && (x.LineBreaks > 0)));
    }

    private static string Place(string source, Func<SqlToken, bool>? isSeparate = null)
    {
        var tokens = SyntaxSource.Read(source).Tokens.Span;
        var placements = new CommentPlacement[tokens.Length];
        for (var i = 0; i < tokens.Length; i++)
        {
            placements[i] = isSeparate?.Invoke(tokens[i]) == true ? CommentPlacement.OwnLine : CommentPlacement.None;
        }

        CommentPlacer.Place(tokens, 0, new TokenSpacing(source, tokens, new SqlTokenRoles[tokens.Length]), placements);

        return String.Join(' ', placements.Where(static x => x != CommentPlacement.None));
    }
}
