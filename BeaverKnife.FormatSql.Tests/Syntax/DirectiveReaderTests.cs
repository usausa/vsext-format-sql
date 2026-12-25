namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Options;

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
    public void AccessorDirectives(string comment, DirectiveKind expected)
    {
        Assert.Equal(expected, DirectiveReader.Read(comment, DirectiveSyntax.Accessor));
    }

    [Theory]
    [InlineData("/*%if a != null */", DirectiveKind.Open)]
    [InlineData("/*%elseif a */", DirectiveKind.Middle)]
    [InlineData("/*%else*/", DirectiveKind.Middle)]
    [InlineData("/*%else */", DirectiveKind.Middle)]
    [InlineData("/*%for a : b */", DirectiveKind.Open)]
    [InlineData("/*%end*/", DirectiveKind.Close)]
    [InlineData("/*%expand*/", DirectiveKind.None)]
    [InlineData("/*%populate*/", DirectiveKind.None)]
    [InlineData("/*%ending*/", DirectiveKind.None)]
    [InlineData("/* %if a */", DirectiveKind.None)]
    [InlineData("/* end */", DirectiveKind.None)]
    [InlineData("/* id */", DirectiveKind.None)]
    [InlineData("/*# order */", DirectiveKind.None)]
    [InlineData("/*!using a */", DirectiveKind.None)]
    [InlineData("/**/", DirectiveKind.None)]
    public void DomaDirectives(string comment, DirectiveKind expected)
    {
        Assert.Equal(expected, DirectiveReader.Read(comment, DirectiveSyntax.Doma));
    }

    [Theory]
    [InlineData("/*IF a != null*/", DirectiveKind.Open)]
    [InlineData("/*IF\r\n a*/", DirectiveKind.Open)]
    [InlineData("/*ELIF a*/", DirectiveKind.Middle)]
    [InlineData("/*FOR a*/", DirectiveKind.Open)]
    [InlineData("/*ELSE*/", DirectiveKind.Middle)]
    [InlineData("/*BEGIN*/", DirectiveKind.Open)]
    [InlineData("/*END*/", DirectiveKind.Close)]
    [InlineData("/*FIRST*/", DirectiveKind.Open)]
    [InlineData("/*NEXT*/", DirectiveKind.Open)]
    [InlineData("/*LAST*/", DirectiveKind.Open)]
    [InlineData("/*IF*/", DirectiveKind.None)]
    [InlineData("/*IFA b*/", DirectiveKind.None)]
    [InlineData("/*END */", DirectiveKind.None)]
    [InlineData("/*if a*/", DirectiveKind.None)]
    [InlineData("/* IF a*/", DirectiveKind.None)]
    [InlineData("/*id*/", DirectiveKind.None)]
    [InlineData("/*$order*/", DirectiveKind.None)]
    [InlineData("/*%if a */", DirectiveKind.None)]
    [InlineData("/**/", DirectiveKind.None)]
    public void S2DaoDirectives(string comment, DirectiveKind expected)
    {
        Assert.Equal(expected, DirectiveReader.Read(comment, DirectiveSyntax.S2Dao));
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
