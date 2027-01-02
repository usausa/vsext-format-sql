# BeaverKnife.FormatSql

[![Visual Studio Marketplace](https://badgen.net/vs-marketplace/v/usausa.BeaverKnifeFormatSql)](https://marketplace.visualstudio.com/items?itemName=usausa.BeaverKnifeFormatSql)
[![NuGet](https://img.shields.io/nuget/v/BeaverKnife.FormatSql.Tool.svg)](https://www.nuget.org/packages/BeaverKnife.FormatSql.Tool)

## What is this?

SQL formatter for Visual Studio 2026 and the command line, with support for 2-way SQL.  
It changes only whitespace, line breaks and the case of keywords. The case of functions, data types and names, line endings, encoding and the end of the file are changed only by the settings. Aliases, `AS` and `;` are not added. Parentheses are added only by `conditions.addParentheses`.

### 2-way SQL

2-way SQL has directives and parameters in comments, and can also be executed as is. The syntax of [Smart.Data.Accessor](https://github.com/usausa/Smart-Net-Data-Accessor) is supported. Directives are put on their own lines, and parameters stay with their sample values.

Before:

```sql
select Id, Name from Users
where Deleted = 0
/*% if (name is not null) { */ and Name = /*@ name */'abc' /*% } */
/*% if (kinds.Length > 0) { */
        and Kind in /*@ kinds */('A','B')
/*% } */
order by /*# order */Id limit /*@ limit */10
```

After:

```sql
SELECT
    Id,
    Name
FROM Users
WHERE
    Deleted = 0
/*% if (name is not null) { */
    AND Name = /*@ name */'abc'
/*% } */
/*% if (kinds.Length > 0) { */
    AND Kind IN /*@ kinds */('A', 'B')
/*% } */
ORDER BY /*# order */Id
LIMIT /*@ limit */10
```

### SQL

Before:

```sql
select u.Id, u.Name, COUNT(*) as Cnt from Users u
left join Orders o on o.UserId=u.Id and o.Deleted=0
where u.Status=1 and u.Id in (select UserId from Members where GroupId=10)
group by u.Id, u.Name
```

After:

```sql
SELECT
    u.Id,
    u.Name,
    COUNT(*) AS Cnt
FROM Users u
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
WHERE
    u.Status = 1
    AND u.Id IN (
        SELECT UserId
        FROM Members
        WHERE GroupId = 10
    )
GROUP BY
    u.Id,
    u.Name
```

| Statements | |
|---|---|
| Formatted | `SELECT`, `INSERT`, `UPDATE`, `DELETE`, `MERGE` and `VALUES`, also with CTEs and set operators such as `UNION`, and `CREATE TABLE`, `CREATE VIEW` and `CREATE INDEX` |
| Not changed | Other statements such as `ALTER TABLE`, procedures, functions and triggers, and lines of tools such as `GO` |

There is no setting for the database. The results have been checked with PostgreSQL, SQLite, SQL Server and MySQL.

## Visual Studio extension

For Visual Studio 2026 18.12 or later (x64 and Arm64).

- Formats SQL files on save
- `Tools > Format SQL Document` (`Ctrl+K, Ctrl+3`, also in the context menu of the SQL editor) formats the active document
- `Format SQL in Solution`, `Format SQL in Project` and `Format SQL in Folder` in the context menus of Solution Explorer format the `.sql` files shown under the selected item. The files are saved, except open documents that already have unsaved changes. Linked files outside the solution and project folders, and files behind symbolic links or junctions, are skipped
- Errors are shown in the Error List, and the log in the `Format SQL` pane of the Output window

| Setting | Default | Description |
|---|---|---|
| Format on save | `true` | Format `.sql` files when they are saved |
| Save timeout (ms) | `1000` | Skip formatting on save when it takes longer than this time (100-10000) |

To change the settings, search for `Format SQL` in `Tools > Options`. To change the shortcut, search for `FormatDocumentCommand` in `Tools > Options > Environment > Keyboard`.

Visual Studio indents new lines by the editor settings, not by `.format-sql.json`. To use the same indentation, set it in `.editorconfig` (`indent_style`, `indent_size` and `tab_width` correspond to `indentStyle`, `indentSize` and `tabWidth`).

```ini
[*.sql]
indent_style = space
indent_size = 4
```

## .NET tool

Requires the .NET 10 runtime or later.

```
dotnet tool install -g BeaverKnife.FormatSql.Tool
```

```
format-sql check src
format-sql check src --format sarif > format-sql.sarif
format-sql format src --dry-run --format diff
format-sql format src --write
format-sql format - --stdin-filename src/Query.sql --stdout < src/Query.sql
format-sql config show src/Query.sql
```

| Command | Description |
|---|---|
| `check <paths>` | Check whether files need formatting |
| `format <paths>` | Format files. Specify `--write`, `--dry-run` or `--stdout` |
| `config show <path>` | Show the resolved configuration for a file |

| Option | Description |
|---|---|
| `--write` | Write formatted files |
| `--dry-run` | Report changes without writing files |
| `--stdout` | Write the formatted text to stdout. Requires `-` as the path |
| `--format <format>` | Report format: `text`, `json`, `diff` or `sarif`. `diff` is only available with `format --dry-run`, and `sarif` (SARIF 2.1.0) with `check` |
| `--exclude <pattern>` | Glob pattern of paths to exclude, relative to the current folder. `.git`, `bin` and `obj` in a folder are always skipped |
| `--stdin-filename <path>` | Path used for configuration when reading from stdin (`-`) |

`--stdout` writes the whole text in the input encoding (`encoding` when set) and writes diagnostics to stderr. Nothing is written to stdout on errors. An excluded file is written as is.

A file whose encoding differs from `encoding` needs formatting. The `text` report adds `(encoding utf-16le -> utf-8)`, the `json` report has `sourceEncoding` and `outputEncoding`, and the `diff` report writes `encoding <path>: utf-16le -> utf-8` before the changes. A UTF-8 BOM is shown as U+FEFF at the start of `diff`.

`--format sarif` reports a file that needs formatting as a warning (`SQLFORMAT001`) at the first difference (line 1 when only the encoding differs), and file errors as errors. Paths are relative to the current directory (`%SRCROOT%`).

| Exit code | Meaning |
|---|---|
| `0` | Success |
| `1` | Files need formatting (`check`) |
| `2` | Error |
| `130` | Canceled |

JSON report schemas: [cli-result](https://github.com/usausa/vsext-format-sql/blob/main/schemas/cli-result.schema.json), [config-show](https://github.com/usausa/vsext-format-sql/blob/main/schemas/config-show.schema.json)

## Configuration

`.format-sql.json` ([schema](https://github.com/usausa/vsext-format-sql/blob/main/schemas/format-sql.schema.json)) is searched from the folder of the target file to the parent folders, and the first one is used.  
Comments and trailing commas are allowed.

```json
{
  "$schema": "https://raw.githubusercontent.com/usausa/vsext-format-sql/main/schemas/format-sql.schema.json",
  "exclude": [ "Generated", "**/*.g.sql" ],
  "indentStyle": "space",
  "indentSize": 4,
  "tabWidth": 4,
  "endOfLine": "crlf",
  "encoding": "utf-8-bom",
  "insertFinalNewline": true,
  "maxBlankLines": 1,
  "maxLineLength": 80,
  "indentComments": true,
  "letterCase": {
    "keywords": "upper",
    "functions": "preserve",
    "dataTypes": "preserve",
    "identifiers": "preserve",
    "extraKeywords": [ "TRUE", "FALSE" ],
    "ignoredKeywords": []
  },
  "statements": {
    "break": "ifWritten"
  },
  "clauses": {
    "bodyPosition": "ifMultiline",
    "limitValuePosition": "sameLine"
  },
  "lists": {
    "break": "always",
    "commaPosition": "trailing"
  },
  "conditions": {
    "break": "always",
    "logicalOperatorPosition": "leading",
    "addParentheses": "never"
  },
  "parentheses": {
    "break": "ifLong",
    "functionArgumentsClosePosition": "nextLine",
    "conditionContentPosition": "nextLine",
    "conditionClosePosition": "nextLine",
    "alignConditionContent": false
  },
  "caseExpressions": {
    "break": "always",
    "position": "sameLine"
  },
  "joins": {
    "breakBeforeCondition": "ifMultiline",
    "onPosition": "leading",
    "indent": false
  },
  "subqueries": {
    "break": "always",
    "openPosition": "sameLine",
    "derivedTableClosePosition": "outer"
  },
  "ctes": {
    "namePosition": "sameLine",
    "indentNames": true,
    "indentQueries": true
  },
  "insert": {
    "maxLineLength": null,
    "breakSingleLineValuesStatements": "ifWritten",
    "breakLists": "ifLong",
    "columnsPosition": "sameLine",
    "valuesPosition": "sameLine",
    "breakMultiRowColumns": "ifLong",
    "multiRowColumnsPosition": "sameLine"
  },
  "createTable": {
    "alignColumnDefinitions": false
  },
  "directives": {
    "break": "always",
    "indent": false
  }
}
```

| Key | Default | Description |
|---|---|---|
| `exclude` | `[]` | Glob patterns relative to the configuration file. A pattern without `/` matches a name at any level. `/Generated` matches only the one next to the configuration file |
| `indentStyle` | `space` | `space` or `tab` |
| `indentSize` | `4` | Indent size (1-100) |
| `tabWidth` | `indentSize` | Tab width (1-100) |
| `endOfLine` | `null` | `lf` or `crlf`. Line breaks in strings, quoted names, `@formatter:off` parts and lines of tools are not changed (`null` keeps line breaks) |
| `encoding` | `null` | `utf-8`, `utf-8-bom`, `utf-16le` or `utf-16be`. Files are written in this encoding (`null` keeps the encoding). The encoding of documents open in Visual Studio is not changed |
| `insertFinalNewline` | `null` | `true`: end the file with one line break, `false`: remove whitespace at the end of the file (`null` keeps the end of the file) |
| `maxBlankLines` | `1` | Maximum number of consecutive blank lines (`null` for unlimited) |
| `maxLineLength` | `80` | Default limit of the line length. Break lines that exceed it at clauses, list items, conditions and parentheses (`null` for unlimited) |
| `indentComments` | `true` | Move the other lines of multi-line comments by the same width as the start of the comment |
| `letterCase.keywords` | `upper` | Case of keywords: `upper`, `lower` or `preserve` |
| `letterCase.functions` | `preserve` | Case of functions, such as `COUNT(...)` and `CURRENT_TIMESTAMP` |
| `letterCase.dataTypes` | `preserve` | Case of data types in `CAST`, `CONVERT`, `::` and `CREATE TABLE` |
| `letterCase.identifiers` | `preserve` | Case of the other words, such as the names of tables, columns and aliases. Quoted names are not changed. Keep `preserve` when the database distinguishes the case of names |
| `letterCase.extraKeywords` | `[]` | Words that follow `letterCase.keywords` in addition to the built-in keywords |
| `letterCase.ignoredKeywords` | `[]` | Words that follow `letterCase.identifiers` instead of `letterCase.keywords` |
| `statements.break` | `ifWritten` | `always`, `ifWritten` or `ifLong`. Break statements into lines, with each clause on its own line |
| `clauses.bodyPosition` | `ifMultiline` | Position of the bodies of clauses, such as `SELECT`, `FROM` and `WHERE`: `sameLine`, `nextLine` or `ifMultiline`. `ifMultiline`: put bodies with line breaks outside parentheses on the next line |
| `clauses.limitValuePosition` | `sameLine` | Position of the values of `LIMIT`, `OFFSET` and `FETCH NEXT` |
| `lists.break` | `always` | `always`, `ifWritten` or `ifLong`. Put each list item on its own line |
| `lists.commaPosition` | `trailing` | Put commas at the start (`leading`) or the end (`trailing`) of lines |
| `conditions.break` | `always` | `always`, `ifWritten` or `ifLong`. Break conditions at each `AND` and `OR` |
| `conditions.logicalOperatorPosition` | `leading` | Put `AND` and `OR` at the start (`leading`) or the end (`trailing`) of lines |
| `conditions.addParentheses` | `never` | Add parentheses to each condition joined by `AND` and `OR`: `never`, `ifOr` (only where the conditions are joined by `OR`) or `always`. Existing parentheses are kept. Conditions with `||` or `:=` outside parentheses are left as they are, because MySQL reads them with a lower priority than `AND` |
| `parentheses.break` | `ifLong` | `ifWritten` or `ifLong`. Break other parentheses, such as arguments, `IN` lists and conditions, into lines. Subqueries, the lists of `INSERT` and the columns of `CREATE TABLE` have their own settings |
| `parentheses.functionArgumentsClosePosition` | `nextLine` | Position of `)` of function arguments that are broken into lines. `ifWritten` keeps the line break before `)` |
| `parentheses.conditionContentPosition` | `nextLine` | Position of the content of conditions in parentheses and `(CASE ... END)` that are broken into lines. `ifWritten` keeps the line break after `(` |
| `parentheses.conditionClosePosition` | `nextLine` | Position of `)` of the same parentheses. `ifWritten` keeps the line break before `)` |
| `parentheses.alignConditionContent` | `false` | Align the lines of conditions in parentheses with the text after `(`, when the first condition is on the same line |
| `caseExpressions.break` | `always` | `always`, `ifWritten`, `ifMultipleWhen` or `ifLong`. Break `CASE` into lines |
| `caseExpressions.position` | `sameLine` | Position of `CASE` after a keyword or operator |
| `joins.breakBeforeCondition` | `ifMultiline` | `always`, `ifWritten`, `ifMultiline` or `ifLong`. Break lines between the table and the condition of `JOIN`, and of `USING` in `MERGE` |
| `joins.onPosition` | `leading` | Break `JOIN` conditions before `ON` (`leading`) or after `ON` (`trailing`) |
| `joins.indent` | `false` | Indent `JOIN` from `FROM` |
| `subqueries.break` | `always` | `always`, `ifWritten` or `ifLong`. Break subqueries and the queries of `WITH` into lines |
| `subqueries.openPosition` | `sameLine` | Position of `(` of subqueries after a keyword or operator |
| `subqueries.derivedTableClosePosition` | `outer` | Indent `)` of subqueries in `FROM`, `JOIN` and `USING` like the line of `(` (`outer`) or like the content (`inner`) |
| `ctes.namePosition` | `sameLine` | Position of the first name of `WITH` |
| `ctes.indentNames` | `true` | Indent the names of `WITH` that are put on the next line |
| `ctes.indentQueries` | `true` | Indent the statements of `WITH` from their names |
| `insert.maxLineLength` | `null` | Limit of the lines with the columns or the values of `INSERT`, used in place of `maxLineLength` (`null` for the same limit) |
| `insert.breakSingleLineValuesStatements` | `ifWritten` | `ifWritten` or `ifLong`. Break `INSERT ... VALUES` written on one line, with any number of rows. `ifWritten`: keep it on one line, even when it exceeds `maxLineLength`. Applies when `statements.break` is `ifWritten` |
| `insert.breakLists` | `ifLong` | `always`, `ifWritten`, `ifLong` or `never`. Put each column and value of `INSERT` on its own line, for one row and `INSERT ... SELECT` |
| `insert.columnsPosition` | `sameLine` | Position of the column list of `INSERT`, for one row and `INSERT ... SELECT` |
| `insert.valuesPosition` | `sameLine` | Position of the values of `INSERT` with one row |
| `insert.breakMultiRowColumns` | `ifLong` | `always`, `ifWritten`, `ifLong` or `never`. Put each column of `INSERT` on its own line when there are two or more rows. Each row stays on one line |
| `insert.multiRowColumnsPosition` | `sameLine` | Position of the column list of `INSERT` with two or more rows |
| `createTable.alignColumnDefinitions` | `false` | Align the column definitions of `CREATE TABLE` |
| `directives.break` | `always` | `always` or `ifWritten`. Put each 2-way SQL directive on its own line |
| `directives.indent` | `false` | Indent 2-way SQL directives like the text after them. `false`: put them at the start of the line |

The values of the `break` and `break...` keys decide when to break lines.

| Value | Description |
|---|---|
| `always` | Always break |
| `ifWritten` | Break when the input has a line break there |
| `ifMultipleWhen` | Break `CASE` with two or more `WHEN` (`caseExpressions.break` only) |
| `ifMultiline` | Break when the content has line breaks |
| `ifLong` | Break only when needed, such as for `maxLineLength` and comments |
| `never` | Break only when needed for comments and content with line breaks, even when the line exceeds `maxLineLength` |

The values of the `position` and `...Position` keys without a description are `sameLine` and `nextLine`.

See [configuration examples](https://github.com/usausa/vsext-format-sql/blob/main/docs/configuration-examples.md) for the output of each setting, and for the settings of whole layouts.

## Excluding part of a file

The part between the comments `@formatter:off` and `@formatter:on` is not formatted. Without `@formatter:on`, the rest of the file is not formatted.

```sql
-- @formatter:off
INSERT INTO Kinds (Id, Name) VALUES (1,  'A');
INSERT INTO Kinds (Id, Name) VALUES (10, 'B');
-- @formatter:on
```

- A reason can follow the marker after a space or symbol, e.g. `@formatter:off: aligned by hand`.
- `/* @formatter:off */` can also be used, except in 2-way SQL, where `/*@ ... */` is a parameter.
- `encoding` and `insertFinalNewline` are applied to the whole file.

To exclude whole files, use `exclude`.

## Limitations

- The syntax is not checked. Files with unclosed parentheses, strings or comments, or with templates such as `{{ }}`, are not formatted (`SQLFORMAT100`).
- 2-way SQL whose branches have different numbers of parentheses is not formatted (`SQLFORMAT100`).
- A statement that is not formatted, such as `IF`, `WHILE` or `ALTER TABLE`, continues to the next `;` or `GO`, so statements written after it without `;` are not formatted either. `SET`, `USE`, `PRINT`, `TRUNCATE`, `DROP`, `COMMIT`, `ROLLBACK`, `EXEC`, `BEGIN TRAN` and `DECLARE @…` end at the next line that starts with a statement.
- Files with `#` comments of MySQL are not formatted (`SQLFORMAT101`).
- SQLite and MySQL use the text of an expression without an alias as the column heading, so the heading changes together with the text.
- Names spelled like keywords of other databases, such as a column named `Straight_Join` in SQL Server, can be changed by `letterCase.keywords`. Add them to `letterCase.ignoredKeywords`, or quote them, when the database distinguishes the case of names.
- Files other than UTF-8 and UTF-16 with BOM are not formatted, except documents open in Visual Studio.
- Up to 16M characters per file.
- The Visual Studio extension does not format a document after Save As (`SQLFORMAT301`). Reopen the solution to format it.
- In rare cases, Visual Studio does not load the extension when it starts together with a solution, and files are not formatted on save. Run `Format SQL Document` once, or restart Visual Studio.
