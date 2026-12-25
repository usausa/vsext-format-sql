namespace BeaverKnife.FormatSql.Core.Configuration;

public sealed class GlobPatternTests
{
    [Theory]
    [InlineData("obj", "obj/Debug/Query.sql", true)]
    [InlineData("obj", "src/obj/Query.sql", true)]
    [InlineData("obj", "object/Query.sql", false)]
    [InlineData("*.g.sql", "Views/Query.g.sql", true)]
    [InlineData("Query?.sql", "Query1.sql", true)]
    [InlineData("Query?.sql", "Query10.sql", false)]
    [InlineData("Views/*.sql", "Views/Query.sql", true)]
    [InlineData("Views/*.sql", "Views/Sub/Query.sql", false)]
    [InlineData("Views/**/*.sql", "Views/Query.sql", true)]
    [InlineData("Views/**/*.sql", "Views/A/B/Query.sql", true)]
    [InlineData("**/Generated/**", "src/Generated/Query.sql", true)]
    [InlineData("./Views", "Views/Query.sql", true)]
    [InlineData("./Views", "src/Views/Query.sql", false)]
    [InlineData("/Views", "Views/Query.sql", true)]
    [InlineData("/Views", "src/Views/Query.sql", false)]
    [InlineData("/*.g.sql", "Query.g.sql", true)]
    [InlineData("/*.g.sql", "Views/Query.g.sql", false)]
    [InlineData("Views/", "Views/Query.sql", true)]
    [InlineData("Views/", "src/Views/Query.sql", true)]
    [InlineData("Views", "src\\Views\\Query.sql", true)]
    [InlineData("a+b", "a+b/Query.sql", true)]
    [InlineData("a+b", "aab/Query.sql", false)]
    public void IsMatch(string pattern, string path, bool expected)
    {
        Assert.Equal(expected, new GlobPattern(pattern, false).IsMatch(path));
    }

    [Fact]
    public void CaseSensitivityIsConfigurable()
    {
        Assert.True(new GlobPattern("views", true).IsMatch("Views/Query.sql"));
        Assert.False(new GlobPattern("views", false).IsMatch("Views/Query.sql"));
    }
}
