# BeaverKnife.FormatSql

## What is this?

SQL formatter for Visual Studio 2026 and the command line.  
Under development. `SELECT`, `INSERT`, `UPDATE`, `DELETE`, `MERGE` and `VALUES` are formatted, also with CTEs and set operators such as `UNION`, and so are `CREATE TABLE`, `CREATE VIEW` and `CREATE INDEX`. Other statements, such as `ALTER TABLE`, are kept as they are.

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

To change the settings, search for `Format SQL` in `Tools > Options`.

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
| `--format <text\|json\|diff\|sarif>` | Report format. `diff` is only available with `format --dry-run`, and `sarif` (SARIF 2.1.0) with `check` |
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
  "endOfLine": "crlf",
  "encoding": "utf-8-bom",
  "insertFinalNewline": true,
  "exclude": [ "Generated", "**/*.g.sql" ]
}
```

| Key | Default | Description |
|---|---|---|
| `indentStyle` | `space` | `space` or `tab` |
| `indentSize` | `4` | Indent size (1-100) |
| `tabWidth` | `indentSize` | Tab width (1-100) |
| `endOfLine` | `null` | `lf` or `crlf` (`null` keeps line breaks) |
| `encoding` | `null` | `utf-8`, `utf-8-bom`, `utf-16le` or `utf-16be`. The .NET tool writes files in this encoding (`null` keeps the encoding). The Visual Studio extension does not change the encoding of open documents |
| `insertFinalNewline` | `null` | `true`: end the file with one line break, `false`: remove whitespace at the end of the file (`null` keeps the end of the file) |
| `exclude` | `[]` | Glob patterns relative to the configuration file. A pattern without `/` matches a name at any level. `/Generated` matches only the one next to the configuration file |

## Limitations

- The .NET tool reads UTF-8 (with or without BOM) and UTF-16 with BOM.
- Up to 16M characters per file.
- The Visual Studio extension does not format a document after Save As (`SQLFORMAT301`), because Visual Studio does not return its current text. Reopen the solution to format the document.
- In rare cases, Visual Studio does not load the extension when it starts together with a solution, and files are not formatted on save. Run `Format SQL Document` once, or restart Visual Studio.
