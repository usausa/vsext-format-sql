namespace BeaverKnife.FormatSql.Core.Cli;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Tools.Files;

public sealed class TargetDiscoveryTests
{
    [Fact]
    public void DirectoriesAreSearchedRecursively()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        var targets = new TargetDiscovery(temp.Path, []).Discover(["."], diagnostics);

        Assert.Empty(diagnostics);
        Assert.Equal(["Schema.sql", "Views/.hidden/Hidden.sql", "Views/Main.sql", "Views/Sub.SQL"], ToDisplay(temp, targets));
    }

    [Fact]
    public void ExplicitFileBypassesDefaultExclusion()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        var targets = new TargetDiscovery(temp.Path, []).Discover(["bin/Generated.sql"], diagnostics);

        Assert.Empty(diagnostics);
        Assert.Equal(["bin/Generated.sql"], ToDisplay(temp, targets));
    }

    [Fact]
    public void ExcludePatternIsApplied()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        var targets = new TargetDiscovery(temp.Path, ["Views/**"]).Discover(["."], diagnostics);

        Assert.Empty(diagnostics);
        Assert.Equal(["Schema.sql"], ToDisplay(temp, targets));
    }

    [Fact]
    public void ExcludedExplicitFileIsReported()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        var targets = new TargetDiscovery(temp.Path, ["*.sql"]).Discover(["Schema.sql"], diagnostics);

        Assert.Empty(targets);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("Schema.sql", diagnostic.Location?.Path);
    }

    [Fact]
    public void DuplicatesAreRemoved()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        var targets = new TargetDiscovery(temp.Path, []).Discover(["Schema.sql", ".", "Schema.sql"], diagnostics);

        Assert.Equal(4, targets.Count);
    }

    [Fact]
    public void MissingPathIsReported()
    {
        using var temp = CreateTree();

        var diagnostics = new List<Diagnostic>();
        new TargetDiscovery(temp.Path, []).Discover(["Missing"], diagnostics);

        Assert.Equal(DiagnosticCodes.NoTarget, Assert.Single(diagnostics).Code);
    }

    private static TempDirectory CreateTree()
    {
        var temp = new TempDirectory();
        temp.Write("Schema.sql", "SELECT 1;");
        temp.Write("Views/Main.sql", "SELECT 1;");
        temp.Write("Views/Sub.SQL", "SELECT 1;");
        temp.Write("Views/.hidden/Hidden.sql", "SELECT 1;");
        temp.Write("Views/Main.sql.cs", "class A;");
        temp.Write("Views/Main.sqlproj", "<Project />");
        temp.Write("bin/Generated.sql", "SELECT 1;");
        temp.Write("obj/Generated.sql", "SELECT 1;");
        temp.Write(".git/Query.sql", "SELECT 1;");
        return temp;
    }

    private static List<string> ToDisplay(TempDirectory temp, IEnumerable<string> paths) =>
        paths.Select(x => PathDisplay.ToDisplay(x, temp.Path)).ToList();
}
