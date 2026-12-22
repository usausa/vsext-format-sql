namespace BeaverKnife.FormatSql.Core.Schemas;

using LateApexEarlySpeed.Json.Schema;

internal static class SchemaValidator
{
    public const string CliResult = "cli-result.schema.json";

    public const string ConfigShow = "config-show.schema.json";

    public const string Configuration = "format-sql.schema.json";

    public static JsonValidator Create(string fileName)
    {
        var validator = new JsonValidator(Read(fileName));
        if (fileName != CliResult)
        {
            validator.AddExternalDocument(Read(CliResult));
        }

        return validator;
    }

    public static void AssertValid(string fileName, string json)
    {
        var result = Create(fileName).Validate(json);
        Assert.True(result.IsValid, String.Join(Environment.NewLine, result.ValidationErrors.Select(static x => $"{x.InstanceLocation} {x.Keyword}: {x.ErrorMessage}")));
    }

    public static string Read(string fileName) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Schemas", fileName));
}
