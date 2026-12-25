namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Options;

public sealed class LetterCaseTests
{
    private const string Source = "select Count(*), cast(Price as Integer) from Users where Deleted = false";

    [Theory]
    [InlineData(ConfigurationKeys.KeywordCase, LetterCase.Upper, "SELECT Count(*), cast(Price AS Integer) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.KeywordCase, LetterCase.Lower, "select Count(*), cast(Price as Integer) from Users where Deleted = false")]
    [InlineData(ConfigurationKeys.KeywordCase, LetterCase.Preserve, "select Count(*), cast(Price as Integer) from Users where Deleted = false")]
    [InlineData(ConfigurationKeys.FunctionCase, LetterCase.Upper, "SELECT COUNT(*), CAST(Price AS Integer) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.FunctionCase, LetterCase.Lower, "SELECT count(*), cast(Price AS Integer) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.FunctionCase, LetterCase.Preserve, "SELECT Count(*), cast(Price AS Integer) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.DataTypeCase, LetterCase.Upper, "SELECT Count(*), cast(Price AS INTEGER) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.DataTypeCase, LetterCase.Lower, "SELECT Count(*), cast(Price AS integer) FROM Users WHERE Deleted = false")]
    [InlineData(ConfigurationKeys.IdentifierCase, LetterCase.Upper, "SELECT Count(*), cast(PRICE AS Integer) FROM USERS WHERE DELETED = FALSE")]
    [InlineData(ConfigurationKeys.IdentifierCase, LetterCase.Lower, "SELECT Count(*), cast(price AS Integer) FROM users WHERE deleted = false")]
    public void KeyChangesItsWords(string key, LetterCase letterCase, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(Source, OptionProperty.CreateOptions(key, letterCase)));
    }

    [Fact]
    public void KeysAreIndependent()
    {
        var options = new FormatterOptions { KeywordCase = LetterCase.Lower, FunctionCase = LetterCase.Upper, DataTypeCase = LetterCase.Upper, IdentifierCase = LetterCase.Lower };

        Assert.Equal("select COUNT(*), CAST(price as INTEGER) from users where deleted = false", FormattingSource.Format(Source, options));
    }

    [Theory]
    [InlineData(LetterCase.Upper, "SELECT Count(*), CAST(Price AS Integer) FROM Users WHERE Deleted = FALSE")]
    [InlineData(LetterCase.Lower, "select Count(*), cast(Price as Integer) from Users where Deleted = false")]
    [InlineData(LetterCase.Preserve, "select Count(*), cast(Price as Integer) from Users where Deleted = false")]
    public void ExtraKeywordsFollowKeywordCase(LetterCase keywordCase, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(Source, new FormatterOptions { KeywordCase = keywordCase, ExtraKeywords = ["FALSE", "Cast"] }));
    }

    [Theory]
    [InlineData(LetterCase.Lower, LetterCase.Upper, "select Count(*), cast(PRICE AS Integer) FROM USERS where DELETED = FALSE")]
    [InlineData(LetterCase.Upper, LetterCase.Lower, "SELECT Count(*), cast(price as Integer) from users WHERE deleted = false")]
    [InlineData(LetterCase.Upper, LetterCase.Preserve, "SELECT Count(*), cast(Price as Integer) from Users WHERE Deleted = false")]
    public void IgnoredKeywordsFollowIdentifierCase(LetterCase keywordCase, LetterCase identifierCase, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(Source, new FormatterOptions { KeywordCase = keywordCase, IdentifierCase = identifierCase, IgnoredKeywords = ["AS", "From"] }));
    }

    [Theory]
    [InlineData(LetterCase.Upper, LetterCase.Lower, "SELECT aa FROM bb WITH (NOLOCK, INDEX (cc), INDEX = dd), ee (ROWLOCK), ff WITH (gg = 1) OPTION (RECOMPILE)")]
    [InlineData(LetterCase.Lower, LetterCase.Upper, "select AA from BB with (nolock, index (CC), index = DD), EE (rowlock), FF with (GG = 1) option (recompile)")]
    [InlineData(LetterCase.Preserve, LetterCase.Preserve, "select Aa from Bb with (NoLock, Index (Cc), Index = Dd), Ee (RowLock), Ff with (Gg = 1) option (Recompile)")]
    public void HintsFollowKeywordCase(LetterCase keywordCase, LetterCase identifierCase, string expected)
    {
        const string source = "select Aa from Bb with (NoLock, Index (Cc), Index = Dd), Ee (RowLock), Ff with (Gg = 1) option (Recompile)";

        Assert.Equal(expected, FormattingSource.Format(source, new FormatterOptions { KeywordCase = keywordCase, IdentifierCase = identifierCase, MaxLineLength = null }));
    }

    [Theory]
    [InlineData("select \"Aa\", [Bb], `Cc`, @Dd, :Ee, $1, 'Ff', N'Gg', x'1f', 0x1Ff, 1e5, %(Hh)s from \"Ii\".[Jj]", "SELECT \"Aa\", [Bb], `Cc`, @Dd, :Ee, $1, 'Ff', N'Gg', x'1f', 0x1Ff, 1e5, %(Hh)s FROM \"Ii\".[Jj]")]
    [InlineData("select Aa from Bb where Cc = /*@ Dd */Ee and Ff = /*# Gg */Hh.Ii and Jj in /*@ Kk */('Ll', 'Mm') /* Nn */", "SELECT AA FROM BB WHERE CC = /*@ Dd */Ee AND FF = /*# Gg */Hh.Ii AND JJ IN /*@ Kk */('Ll', 'Mm') /* Nn */")]
    [InlineData("select Aa from Bb where Cc = /*@ Dd */null -- Ee", "SELECT AA FROM BB WHERE CC = /*@ Dd */NULL -- Ee")]
    [InlineData("select Aa /*% if (Bb(Cc)) { */ , Dd /*% } else { */ , Ee(1) /*% } */ from Ff", "SELECT AA /*% if (Bb(Cc)) { */ , DD /*% } else { */ , EE(1) /*% } */ FROM FF")]
    [InlineData("select Aa.Bb(1), Cc::Dd(1), :Ee.Ff, Gg::Int from Hh", "SELECT AA.Bb(1), CC::Dd(1), :Ee.Ff, GG::INT FROM HH")]
    [InlineData("select Aa from Bb /* @formatter:off */ where Cc = Dd(1) /* @formatter:on */ order by Ee", "SELECT AA FROM BB /* @formatter:off */ where Cc = Dd(1) /* @formatter:on */ ORDER BY EE")]
    public void OtherTextIsNotChanged(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, Create(LetterCase.Upper) with { MaxLineLength = null }));
    }

    [Fact]
    public void OtherStatementsAreNotChanged()
    {
        const string source = "declare @a Int = Aa(1);\nselect Bb(@a) from Cc;\ndrop table Dd;\nselect Ee(@a) from Ff\ngo\nexec Gg Hh;\n-- @formatter:off\nselect Ii(@a) from Jj;\n-- @formatter:on\nselect Kk(@a) from Ll";

        Assert.Equal(
            "declare @a Int = Aa(1);\nSELECT BB(@a) FROM CC;\ndrop table Dd;\nSELECT EE(@a) FROM FF\ngo\nexec Gg Hh;\n-- @formatter:off\nselect Ii(@a) from Jj;\n-- @formatter:on\nSELECT KK(@a) FROM LL",
            FormattingSource.Format(source, Create(LetterCase.Upper)));
    }

    [Theory]
    [InlineData(LetterCase.Upper, "select \u00e9a, a\uff41b, \u0131i, \u00dfs, z_9$z from \uff34t", "SELECT \u00e9A, A\uff41B, \u0131I, \u00dfS, Z_9$Z FROM \uff34T")]
    [InlineData(LetterCase.Lower, "SELECT \u00c9A, A\uff21B, \u0130I, \u212aK, Z_9$Z FROM \uff34T", "select \u00c9a, a\uff21b, \u0130i, \u212ak, z_9$z from \uff34t")]
    public void OnlyAsciiLettersAreChanged(LetterCase letterCase, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, Create(letterCase)));
    }

    [Theory]
    [InlineData(ConfigurationKeys.FunctionCase, LetterCase.Upper, "SELECT Id, COUNT(*) FROM Users")]
    [InlineData(ConfigurationKeys.IdentifierCase, LetterCase.Lower, "SELECT id, Count(*) FROM users")]
    public void FormattedWordsHaveNoEdits(string key, LetterCase letterCase, string source)
    {
        Assert.Empty(SqlFormatter.Format(source, OptionProperty.CreateOptions(key, letterCase), TestContext.Current.CancellationToken).Edits);
    }

    private static FormatterOptions Create(LetterCase letterCase) =>
        new() { KeywordCase = letterCase, FunctionCase = letterCase, DataTypeCase = letterCase, IdentifierCase = letterCase };
}
