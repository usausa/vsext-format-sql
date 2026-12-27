namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class DirectiveReaderTests
{
    [Theory]
    [InlineData("/*% if (a) { */", DirectiveKind.Open)]
    [InlineData("/*% if (a) {\r\n*/", DirectiveKind.Open)]
    [InlineData("/*% foreach (var a in b) { */", DirectiveKind.Open)]
    [InlineData("/*% } else { */", DirectiveKind.Middle)]
    [InlineData("/*%} else if (a) {*/", DirectiveKind.Middle)]
    [InlineData("/*% } */", DirectiveKind.Close)]
    [InlineData("/*%}*/", DirectiveKind.Close)]
    [InlineData("/*% if (a) { } */", DirectiveKind.Other)]
    [InlineData("/* % var a = 1; */", DirectiveKind.Other)]
    [InlineData("/*!using System.Text */", DirectiveKind.Other)]
    [InlineData("/*!helper Sample.Helper */", DirectiveKind.Other)]
    [InlineData("/*!usings */", DirectiveKind.None)]
    [InlineData("/*!40101 SET a = 1 */", DirectiveKind.None)]
    [InlineData("/*@ id */", DirectiveKind.None)]
    [InlineData("/*# order */", DirectiveKind.None)]
    [InlineData("/*+ hint */", DirectiveKind.None)]
    [InlineData("/* id */", DirectiveKind.None)]
    [InlineData("/**/", DirectiveKind.None)]
    [InlineData("/*IF a */", DirectiveKind.None)]
    [InlineData("/*END*/", DirectiveKind.None)]
    [InlineData("/*%if a */", DirectiveKind.Other)]
    public void DirectivesAreRead(string comment, DirectiveKind expected)
    {
        Assert.Equal(expected, DirectiveReader.Read(comment));
    }

    [Theory]
    [InlineData("/*+ INDEX(a) */", true)]
    [InlineData("/*+*/", true)]
    [InlineData("/* + a */", false)]
    [InlineData("/*a+b*/", false)]
    [InlineData("/**/", false)]
    [InlineData("--+ INDEX(a)", false)]
    public void Hints(string comment, bool expected)
    {
        Assert.Equal(expected, DirectiveReader.IsHint(comment));
    }
}
