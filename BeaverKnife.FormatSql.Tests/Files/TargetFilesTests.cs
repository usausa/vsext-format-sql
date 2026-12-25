namespace BeaverKnife.FormatSql.Core.Files;

public sealed class TargetFilesTests
{
    private static readonly string Root = Path.GetFullPath("/work");

    private static readonly string Project = Combine("App");

    [Theory]
    [InlineData("A.sql", true)]
    [InlineData("A.SQL", true)]
    [InlineData("A.sql.cs", false)]
    [InlineData("A.sqlproj", false)]
    public void ExtensionDecidesTarget(string path, bool expected)
    {
        Assert.Equal(expected, TargetFiles.IsTarget(path));
    }

    [Fact]
    public void FilesAreSortedWithoutDuplicates()
    {
        var selection = Select(null, File("App", "B.sql"), File("App", "A.sql"), File("App", "A.cs"), File("App", "b.SQL"), File("Lib", "C.sql"));

        Assert.Equal([Combine("App", "A.sql"), Combine("App", "B.sql"), Combine("Lib", "C.sql")], selection.Files);
        Assert.Empty(selection.Outside);
    }

    [Theory]
    [InlineData("")]
    [InlineData("/")]
    public void FolderSelectsFilesBelow(string suffix)
    {
        var folder = Combine("app", "views") + suffix;

        var selection = Select(folder, File("App", "A.sql"), File("App", "Views", "B.sql"), File("App", "Views", "Sub", "C.sql"), File("App", "Views2", "D.sql"));

        Assert.Equal([Combine("App", "Views", "B.sql"), Combine("App", "Views", "Sub", "C.sql")], selection.Files);
    }

    [Fact]
    public void LinkedFileIsSelectedByDisplayedFolder()
    {
        var file = new ProjectFile(Combine("Shared", "A.sql"), Path.Combine("Links", "A.sql"), Project);

        Assert.Equal([Combine("Shared", "A.sql")], Select(Combine("App", "Links"), file).Files);
        Assert.Empty(Select(Combine("Shared"), file).Files);
    }

    [Fact]
    public void FileOutsideRootsIsSeparated()
    {
        var outside = Path.GetFullPath("/work2/A.sql");

        var selection = Select(null, new ProjectFile(outside, "A.sql", Project), File("App", "B.sql"));

        Assert.Equal([Combine("App", "B.sql")], selection.Files);
        Assert.Equal([outside], selection.Outside);
    }

    [Theory]
    [InlineData("App/Shared", "App/Shared/A.sql")]
    [InlineData("App/Shared", "App/Shared/Views/A.sql")]
    [InlineData("App/A.sql", "App/A.sql")]
    public void FileBehindLinkIsSeparated(string link, string path)
    {
        var linked = Combine(path.Split('/'));

        var selection = TargetFiles.Select([new ProjectFile(linked, null, Project), File("App", "B.sql")], null, [Root], x => x == Combine(link.Split('/')));

        Assert.Equal([Combine("App", "B.sql")], selection.Files);
        Assert.Equal([linked], selection.Outside);
    }

    [Fact]
    public void LinkAboveProjectIsAllowed()
    {
        var selection = TargetFiles.Select([File("App", "A.sql")], null, [Root, Project], static x => x == Project);

        Assert.Equal([Combine("App", "A.sql")], selection.Files);
        Assert.Empty(selection.Outside);
    }

    [Fact]
    public void DriveRootContainsAllFiles()
    {
        var selection = TargetFiles.Select([File("App", "A.sql")], null, [Path.GetPathRoot(Root)!]);

        Assert.Equal([Combine("App", "A.sql")], selection.Files);
    }

    private static TargetSelection Select(string? folder, params ProjectFile[] files) => TargetFiles.Select(files, folder, [Root]);

    private static ProjectFile File(params string[] names) => new(Combine(names), null, Project);

    private static string Combine(params string[] names) => Path.Combine([Root, .. names]);
}
