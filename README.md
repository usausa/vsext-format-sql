# BeaverKnife.FormatSql

[![Visual Studio Marketplace](https://badgen.net/vs-marketplace/v/usausa.BeaverKnifeFormatSql)](https://marketplace.visualstudio.com/items?itemName=usausa.BeaverKnifeFormatSql)
[![NuGet](https://img.shields.io/nuget/v/BeaverKnife.FormatSql.Tool.svg)](https://www.nuget.org/packages/BeaverKnife.FormatSql.Tool)

## What is this?

SQL formatter for Visual Studio 2026 and the command line, with support for 2-way SQL.  
It changes only whitespace, line breaks and the case of keywords. The case of functions, data types and names, line endings, encoding and the end of the file are changed only by the settings. Aliases, `AS` and `;` are not added.

### 2-way SQL

2-way SQL has directives and parameters in comments, and can also be executed as is. Directives are put on their own lines, and parameters stay with their sample values.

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

`directiveSyntax` selects the syntax of directives.

| `directiveSyntax` | Directives | Libraries |
|---|---|---|
| `accessor` (default) | `/*% if (...) { */`, `/*% } else { */`, `/*% } */` | [Smart.Data.Accessor](https://github.com/usausa/Smart-Net-Data-Accessor) |
| `doma` | `/*%if ... */`, `/*%else*/`, `/*%end*/` | Doma, Komapper, EasySqlParser |
| `s2dao` | `/*IF ... */`, `/*ELSE*/`, `/*END*/` | S2Dao, DBFlute, uroboroSQL |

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
| `--exclude <pattern>` | Glob pattern of paths to exclude |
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
  "indentStyle": "space",
  "indentSize": 4,
  "tabWidth": 4,
  "endOfLine": "crlf",
  "encoding": "utf-8-bom",
  "insertFinalNewline": true,
  "maxBlankLines": 1,
  "indentComments": true,
  "maxLineLength": 80,
  "keywordCase": "upper",
  "functionCase": "preserve",
  "dataTypeCase": "preserve",
  "identifierCase": "preserve",
  "extraKeywords": [ "TRUE", "FALSE" ],
  "ignoredKeywords": [],
  "breakStatements": "preserve",
  "breakSubqueries": "always",
  "breakBeforeSubqueries": "never",
  "breakParentheses": "never",
  "breakCase": "always",
  "breakBeforeCase": "never",
  "breakClauseBodies": "multiline",
  "breakListItems": "always",
  "breakConditions": "always",
  "breakJoinTables": "never",
  "breakJoinConditions": "multiline",
  "breakLimits": "never",
  "breakInsertTables": "never",
  "breakInsertLists": "never",
  "breakWithNames": "never",
  "commaPosition": "trailing",
  "logicalOperatorPosition": "leading",
  "joinOnPosition": "leading",
  "derivedTableClosePosition": "outer",
  "indentJoins": false,
  "indentWithNames": true,
  "indentWithQueries": true,
  "alignColumnDefinitions": "never",
  "directiveSyntax": "accessor",
  "breakDirectives": "always",
  "indentDirectives": false,
  "exclude": [ "Generated", "**/*.g.sql" ]
}
```

| Key | Default | Description |
|---|---|---|
| `indentStyle` | `space` | `space` or `tab` |
| `indentSize` | `4` | Indent size (1-100) |
| `tabWidth` | `indentSize` | Tab width (1-100) |
| `endOfLine` | `null` | `lf` or `crlf`. Line breaks in strings, quoted names, `@formatter:off` parts and lines of tools are not changed (`null` keeps line breaks) |
| `encoding` | `null` | `utf-8`, `utf-8-bom`, `utf-16le` or `utf-16be`. Files are written in this encoding (`null` keeps the encoding). The encoding of documents open in Visual Studio is not changed |
| `insertFinalNewline` | `null` | `true`: end the file with one line break, `false`: remove whitespace at the end of the file (`null` keeps the end of the file) |
| `maxBlankLines` | `1` | Maximum number of consecutive blank lines (`null` for unlimited) |
| `indentComments` | `true` | Move the other lines of multi-line comments by the same width as the start of the comment |
| `maxLineLength` | `80` | Break lines that exceed this length at clauses, list items, conditions and parentheses (`null` for unlimited) |
| `keywordCase` | `upper` | Case of keywords: `upper`, `lower` or `preserve` |
| `functionCase` | `preserve` | Case of functions, such as `COUNT(...)` and `CURRENT_TIMESTAMP` |
| `dataTypeCase` | `preserve` | Case of data types in `CAST`, `CONVERT`, `::` and `CREATE TABLE` |
| `identifierCase` | `preserve` | Case of the other words, such as the names of tables, columns and aliases. Quoted names are not changed. Keep `preserve` when the database distinguishes the case of names |
| `extraKeywords` | `[]` | Words that follow `keywordCase` in addition to the built-in keywords |
| `ignoredKeywords` | `[]` | Words that follow `identifierCase` instead of `keywordCase` |
| `breakStatements` | `preserve` | Break statements into lines, with each clause on its own line |
| `breakSubqueries` | `always` | Break subqueries into lines. `multiline`: subqueries in `FROM`, `USING`, `WITH` and `UNION`, and those with clauses other than `SELECT`, `FROM` and `WHERE` |
| `breakBeforeSubqueries` | `never` | Put `(` of subqueries on the line after the preceding keyword or operator |
| `breakParentheses` | `never` | `preserve` or `never`. Break other parentheses, such as arguments, `IN` lists and conditions, into lines |
| `breakCase` | `always` | Break `CASE` into lines. `multiline`: `CASE` with two or more `WHEN` |
| `breakBeforeCase` | `never` | Put `CASE` on the line after the preceding keyword or operator |
| `breakClauseBodies` | `multiline` | Put the bodies of clauses, such as `SELECT`, `FROM` and `WHERE`, on the next line. `multiline`: bodies with line breaks outside parentheses |
| `breakListItems` | `always` | Put each list item on its own line |
| `breakConditions` | `always` | Break conditions at each `AND` and `OR` |
| `breakJoinTables` | `never` | Put the table of `JOIN`, and of `USING` in `MERGE`, on the next line |
| `breakJoinConditions` | `multiline` | Break lines between the table and the condition of `JOIN`, and of `USING` in `MERGE`. `multiline`: conditions with line breaks |
| `breakLimits` | `never` | Put the values of `LIMIT`, `OFFSET` and `FETCH NEXT` on the next line |
| `breakInsertTables` | `never` | Put the table of `INSERT INTO` and `MERGE INTO` on the next line |
| `breakInsertLists` | `never` | Put each column and value of `INSERT` on its own line |
| `breakWithNames` | `never` | Put the first name of `WITH` on the next line |
| `commaPosition` | `trailing` | Put commas at the start (`leading`) or the end (`trailing`) of lines |
| `logicalOperatorPosition` | `leading` | Put `AND` and `OR` at the start (`leading`) or the end (`trailing`) of lines |
| `joinOnPosition` | `leading` | Break `JOIN` conditions before `ON` (`leading`) or after `ON` (`trailing`) |
| `derivedTableClosePosition` | `outer` | Indent `)` of subqueries in `FROM`, `JOIN` and `USING` like the line of `(` (`outer`) or like the content (`inner`) |
| `indentJoins` | `false` | Indent `JOIN` from `FROM` |
| `indentWithNames` | `true` | Indent the names of `WITH` that are put on the next line |
| `indentWithQueries` | `true` | Indent the statements of `WITH` from their names |
| `alignColumnDefinitions` | `never` | Align the column definitions of `CREATE TABLE`. `preserve`: keep aligned definitions and single spaces, and realign the others |
| `directiveSyntax` | `accessor` | Syntax of 2-way SQL directives: `accessor`, `doma` or `s2dao` |
| `breakDirectives` | `always` | `preserve` or `always`. Put each 2-way SQL directive on its own line |
| `indentDirectives` | `false` | Indent 2-way SQL directives like the text after them. `false`: put them at the start of the line |
| `exclude` | `[]` | Glob patterns relative to the configuration file. A pattern without `/` matches a name at any level. `/Generated` matches only the one next to the configuration file |

The values of the `break...` keys are as follows. The table above shows the exceptions.

| Value | Description |
|---|---|
| `preserve` | Break when the input has a line break there |
| `always` | Always break |
| `never` | Break only when needed, such as for `maxLineLength` and comments |
| `multiline` | Break in the cases shown for each key |

See [configuration examples](https://github.com/usausa/vsext-format-sql/blob/main/docs/configuration-examples.md) for the output of each setting, and for the settings that always give the same layout or keep the layout of the input.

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
- Files with `#` comments of MySQL are not formatted (`SQLFORMAT101`).
- SQLite and MySQL use the text of an expression without an alias as the column heading, so the heading changes together with the text.
- Names spelled like keywords of other databases, such as a column named `Straight_Join` in SQL Server, can be changed by `keywordCase`. Add them to `ignoredKeywords`, or quote them, when the database distinguishes the case of names.
- Files other than UTF-8 and UTF-16 with BOM are not formatted, except documents open in Visual Studio.
- Up to 16M characters per file.
- The Visual Studio extension does not format a document after Save As (`SQLFORMAT301`). Reopen the solution to format it.
- In rare cases, Visual Studio does not load the extension when it starts together with a solution, and files are not formatted on save. Run `Format SQL Document` once, or restart Visual Studio.
