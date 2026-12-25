namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class SqlKeywordsTests
{
    [Theory]
    [InlineData("SELECT", SqlKeyword.Select)]
    [InlineData("select", SqlKeyword.Select)]
    [InlineData("Select", SqlKeyword.Select)]
    [InlineData("XMLNAMESPACES", SqlKeyword.XmlNamespaces)]
    [InlineData("raiserror", SqlKeyword.RaisError)]
    [InlineData("auto_increment", SqlKeyword.AutoIncrementOption)]
    [InlineData("AUTOINCREMENT", SqlKeyword.AutoIncrement)]
    [InlineData("System_Time", SqlKeyword.SystemTime)]
    [InlineData("base64", SqlKeyword.Base64)]
    [InlineData("SELECTED", SqlKeyword.None)]
    [InlineData("None", SqlKeyword.None)]
    [InlineData("Id", SqlKeyword.None)]
    [InlineData("", SqlKeyword.None)]
    public void WordsAreFoundInAnyCase(string word, SqlKeyword expected)
    {
        Assert.Equal(expected, SqlKeywords.Find(word));
    }

    [Fact]
    public void TextsAreReadBack()
    {
        foreach (var keyword in Enum.GetValues<SqlKeyword>().Where(static x => x != SqlKeyword.None))
        {
            Assert.Matches("^[A-Z][A-Z0-9_]*$", SqlKeywords.GetUpperText(keyword));
            Assert.Matches("^[a-z][a-z0-9_]*$", SqlKeywords.GetLowerText(keyword));
            Assert.Equal(keyword, SqlKeywords.Find(SqlKeywords.GetUpperText(keyword)));
            Assert.Equal(keyword, SqlKeywords.Find(SqlKeywords.GetLowerText(keyword)));
        }
    }
}
