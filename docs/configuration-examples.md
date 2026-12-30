# Configuration examples

Results of each `.format-sql.json` setting. Keys that are not listed use the default values, and `(default)` marks the default value of the key.

## Settings for a layout

### Default

```sql
SELECT
    u.Id,
    u.Name,
    CASE
        WHEN u.Rank > 10 THEN 'A'
        ELSE 'B'
    END AS Grade
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
WHERE u.Status = 1
ORDER BY u.Name
LIMIT 10 OFFSET 0
```

Statements written on one line stay on one line when they fit in `maxLineLength`. `INSERT ... VALUES` stays on one line even when it does not fit.

```sql
SELECT Id, Name FROM Users WHERE Id = 1
```

### Bodies on the next line

Gives the same layout regardless of the line breaks in the input. Only line breaks that no key covers, such as those in the middle of expressions, are kept.

```json
{
  "maxLineLength": 120,
  "statements": {
    "break": "always"
  },
  "clauses": {
    "bodyPosition": "nextLine",
    "limitValuePosition": "nextLine"
  },
  "caseExpressions": {
    "break": "ifMultipleWhen"
  },
  "joins": {
    "breakBeforeCondition": "always",
    "onPosition": "trailing"
  },
  "insert": {
    "breakLists": "always"
  },
  "createTable": {
    "alignColumnDefinitions": true
  }
}
```

```sql
SELECT
    u.Id,
    u.Name,
    CASE WHEN u.Rank > 10 THEN 'A' ELSE 'B' END AS Grade
FROM
    Users u
INNER JOIN Members m ON
    m.UserId = u.Id
LEFT JOIN Orders o ON
    o.UserId = u.Id
    AND o.Deleted = 0
WHERE
    u.Status = 1
ORDER BY
    u.Name
LIMIT
    10
OFFSET
    0
```

```sql
INSERT INTO Users (
    Id,
    Name
) VALUES (
    1,
    'A'
)
```

### Compact with leading commas

```json
{
  "clauses": {
    "bodyPosition": "sameLine"
  },
  "lists": {
    "commaPosition": "leading"
  },
  "joins": {
    "indent": true
  }
}
```

```sql
SELECT u.Id
    , u.Name
FROM Users u
    INNER JOIN Members m ON m.UserId = u.Id
WHERE u.Status = 1
    AND m.Deleted = 0
```

### Conditions behind parentheses

Breaks subqueries, `CASE` and parentheses where the input has line breaks, and keeps conditions behind `(`.

```json
{
  "maxLineLength": 120,
  "clauses": {
    "bodyPosition": "nextLine",
    "limitValuePosition": "nextLine"
  },
  "parentheses": {
    "break": "ifWritten",
    "functionArgumentsClosePosition": "sameLine",
    "conditionContentPosition": "sameLine",
    "conditionClosePosition": "sameLine",
    "alignConditionContent": true
  },
  "caseExpressions": {
    "break": "ifWritten"
  },
  "joins": {
    "breakBeforeCondition": "always",
    "onPosition": "trailing"
  },
  "subqueries": {
    "break": "ifWritten",
    "derivedTableClosePosition": "inner"
  },
  "createTable": {
    "alignColumnDefinitions": true
  }
}
```

Input:

```sql
select u.Id, u.Name
from Users u
left join (
select UserId from Orders group by UserId) o on o.UserId = u.Id
where u.Status = 1 and u.Id in (select UserId from Members)
and (u.Kind = 'A'
or u.Rank > 10)
order by u.Name
limit 10
```

Result:

```sql
SELECT
    u.Id,
    u.Name
FROM
    Users u
LEFT JOIN (
    SELECT
        UserId
    FROM
        Orders
    GROUP BY
        UserId
    ) o ON
    o.UserId = u.Id
WHERE
    u.Status = 1
    AND u.Id IN (SELECT UserId FROM Members)
    AND (u.Kind = 'A'
         OR u.Rank > 10)
ORDER BY
    u.Name
LIMIT
    10
```

## endOfLine / encoding / insertFinalNewline

`"endOfLine": null` keeps line breaks, and new line breaks use the most common line break in the file. `"encoding": null` keeps the encoding, and `"insertFinalNewline": null` keeps the end of the file.

## maxBlankLines

`1` reduces consecutive blank lines to 1. `0` removes them, and `null` keeps them.

## maxLineLength

`"maxLineLength": 80` (default) breaks lines that exceed 80 characters.

Input:

```sql
SELECT Id, Name FROM Users WHERE Status = 1 AND Kind = 'A' AND Name LIKE 'A%' ORDER BY Name
```

Result:

```sql
SELECT
    Id,
    Name
FROM Users
WHERE
    Status = 1
    AND Kind = 'A'
    AND Name LIKE 'A%'
ORDER BY Name
```

## indentComments

Multi-line comments move as a block. `false` moves only the first line.

Input:

```sql
SELECT Id
FROM Users
WHERE
  Status = 1
  /* Members
     only */
  AND Kind = 'A'
```

`"indentComments": true` (default):

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    /* Members
       only */
    AND Kind = 'A'
```

## letterCase.keywords / letterCase.functions / letterCase.dataTypes / letterCase.identifiers

Input:

```sql
select Count(*), cast(Price as Integer) from Users where Deleted = false
```

`"letterCase": { "keywords": "upper" }` (default):

```sql
SELECT Count(*), cast(Price AS Integer) FROM Users WHERE Deleted = false
```

`"letterCase": { "functions": "upper", "dataTypes": "upper" }`:

```sql
SELECT COUNT(*), CAST(Price AS INTEGER) FROM Users WHERE Deleted = false
```

`"letterCase": { "keywords": "lower", "identifiers": "lower" }`:

```sql
select Count(*), cast(price as Integer) from users where deleted = false
```

## letterCase.extraKeywords / letterCase.ignoredKeywords

Input:

```sql
select Id from Users where Deleted = false order by Id
```

`"letterCase": { "extraKeywords": [ "TRUE", "FALSE" ] }`:

```sql
SELECT Id FROM Users WHERE Deleted = FALSE ORDER BY Id
```

`"letterCase": { "ignoredKeywords": [ "ORDER", "BY" ] }`:

```sql
SELECT Id FROM Users WHERE Deleted = false order by Id
```

## statements.break

Input:

```sql
SELECT Id, Name FROM Users WHERE Status = 1
```

`"statements": { "break": "always" }`:

```sql
SELECT
    Id,
    Name
FROM Users
WHERE Status = 1
```

`"statements": { "break": "ifLong" }` puts statements that fit in `maxLineLength` on one line.

## clauses.bodyPosition

`"clauses": { "bodyPosition": "ifMultiline" }` (default):

```sql
SELECT
    Id,
    Name
FROM Users
WHERE Status = 1
```

`"clauses": { "bodyPosition": "nextLine" }`:

```sql
SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1
```

`"clauses": { "bodyPosition": "sameLine" }`:

```sql
SELECT Id,
    Name
FROM Users
WHERE Status = 1
```

## clauses.limitValuePosition

`"clauses": { "limitValuePosition": "nextLine" }`:

```sql
SELECT Id
FROM Users
ORDER BY Id
LIMIT
    10
OFFSET
    0
```

## lists.break / conditions.break

`"lists": { "break": "ifLong" }` and `"conditions": { "break": "ifLong" }`:

```sql
SELECT Id, Name
FROM Users
WHERE Status = 1 AND Deleted = 0
```

## lists.commaPosition / conditions.logicalOperatorPosition

`"lists": { "commaPosition": "leading" }`:

```sql
SELECT
    Id
    , Name
FROM Users
```

`"conditions": { "logicalOperatorPosition": "trailing" }`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1 AND
    Deleted = 0
```

## conditions.addParentheses

Existing parentheses are kept. Conditions that start with `NOT` or `EXISTS`, and conditions without a comparison, are not changed.

`"conditions": { "addParentheses": "never" }` (default):

```sql
SELECT Id
FROM Users
WHERE
    IsActive = 1
    AND (Value1 > 0 OR Value2 > 0)
```

`"conditions": { "addParentheses": "ifOr" }`:

```sql
SELECT Id
FROM Users
WHERE
    IsActive = 1
    AND ((Value1 > 0) OR (Value2 > 0))
```

`"conditions": { "addParentheses": "always" }`:

```sql
SELECT Id
FROM Users
WHERE
    (IsActive = 1)
    AND ((Value1 > 0) OR (Value2 > 0))
```

## parentheses.break

Input:

```sql
SELECT Id
FROM Users
WHERE Kind IN (
    'A',
    'B'
)
```

`"parentheses": { "break": "ifLong" }` (default):

```sql
SELECT Id
FROM Users
WHERE Kind IN ('A', 'B')
```

`"parentheses": { "break": "ifWritten" }`:

```sql
SELECT Id
FROM Users
WHERE Kind IN (
    'A',
    'B'
)
```

## parentheses.functionArgumentsClosePosition

The results below are with `"parentheses": { "break": "ifWritten" }`.

`"parentheses": { "functionArgumentsClosePosition": "nextLine" }` (default):

```sql
SELECT
    Id,
    COALESCE(
        Name,
        'A'
    ) AS Name
FROM Users
```

`"parentheses": { "functionArgumentsClosePosition": "sameLine" }`:

```sql
SELECT
    Id,
    COALESCE(
        Name,
        'A') AS Name
FROM Users
```

`"parentheses": { "functionArgumentsClosePosition": "ifWritten" }`:

The line break before `)` is kept.

```sql
SELECT
    COALESCE(
        Name,
        'A') AS Name,
    GREATEST(
        Rank,
        Price
    ) AS Score
FROM Users
```

`)` is put on the next line when the last argument has a line comment or a directive line behind it.

## parentheses.conditionContentPosition / parentheses.conditionClosePosition / parentheses.alignConditionContent

These keys are for conditions in parentheses and `(CASE ... END)`. The content of the other parentheses, such as arguments and `IN` lists, is put on the next line.

The results below are with `"parentheses": { "break": "ifWritten" }`.

`"parentheses": { "conditionContentPosition": "nextLine", "conditionClosePosition": "nextLine" }` (default):

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (
        Kind = 'A'
        OR Kind = 'B'
    )
```

`"parentheses": { "conditionContentPosition": "sameLine" }`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
        OR Kind = 'B'
    )
```

`"parentheses": { "conditionContentPosition": "sameLine", "conditionClosePosition": "sameLine" }`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
        OR Kind = 'B')
```

`"parentheses": { "conditionContentPosition": "sameLine", "conditionClosePosition": "sameLine", "alignConditionContent": true }`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
         OR Kind = 'B')
```

`"parentheses": { "conditionContentPosition": "ifWritten", "conditionClosePosition": "ifWritten", "alignConditionContent": true }`:

The line breaks after `(` and before `)` are kept.

```sql
SELECT Id
FROM Users
WHERE
    (
        Kind = 'A'
        OR Kind = 'B'
    )
    AND (Rank > 10
         OR Price > 100)
```

## caseExpressions.break / caseExpressions.position

`"caseExpressions": { "break": "always" }` (default):

```sql
UPDATE Users
SET
    Rank = CASE
        WHEN Status = 1 THEN 10
        ELSE 0
    END
```

`"caseExpressions": { "break": "ifMultipleWhen" }`:

```sql
SELECT
    CASE WHEN Status = 1 THEN 'A' ELSE 'B' END AS Kind,
    CASE
        WHEN Rank > 20 THEN 'A'
        WHEN Rank > 10 THEN 'B'
        ELSE 'C'
    END AS Grade
FROM Users
```

`"caseExpressions": { "position": "nextLine" }`:

```sql
UPDATE Users
SET
    Rank =
        CASE
            WHEN Status = 1 THEN 10
            ELSE 0
        END
```

## joins.breakBeforeCondition / joins.onPosition

`"joins": { "breakBeforeCondition": "ifMultiline" }` (default):

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
```

`"joins": { "breakBeforeCondition": "always" }`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m
    ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
```

`"joins": { "breakBeforeCondition": "always", "onPosition": "trailing" }`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON
    m.UserId = u.Id
LEFT JOIN Orders o ON
    o.UserId = u.Id
    AND o.Deleted = 0
```

`"joins": { "breakBeforeCondition": "ifLong" }`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o ON o.UserId = u.Id
    AND o.Deleted = 0
```

## joins.indent

`"joins": { "indent": true }`:

```sql
SELECT u.Id
FROM Users u
    INNER JOIN Members m ON m.UserId = u.Id
```

## subqueries.break

Input:

```sql
SELECT Id
FROM (
  SELECT * FROM Users WHERE Status = 1) t
WHERE Id IN (SELECT UserId FROM Members)
```

`"subqueries": { "break": "always" }` (default):

```sql
SELECT Id
FROM (
    SELECT *
    FROM Users
    WHERE Status = 1
) t
WHERE Id IN (
    SELECT UserId
    FROM Members
)
```

`"subqueries": { "break": "ifWritten" }`:

```sql
SELECT Id
FROM (
    SELECT *
    FROM Users
    WHERE Status = 1
) t
WHERE Id IN (SELECT UserId FROM Members)
```

`"subqueries": { "break": "ifLong" }`:

```sql
SELECT Id
FROM (SELECT * FROM Users WHERE Status = 1) t
WHERE Id IN (SELECT UserId FROM Members)
```

## subqueries.openPosition

`"subqueries": { "openPosition": "nextLine" }`:

```sql
SELECT Id
FROM Users
WHERE
    Id IN
        (
            SELECT UserId
            FROM Members
            WHERE GroupId = 10
        )
```

## subqueries.derivedTableClosePosition

`"subqueries": { "derivedTableClosePosition": "inner" }`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN (
    SELECT UserId
    FROM Orders
    GROUP BY UserId
    ) o ON o.UserId = u.Id
```

## ctes.namePosition / ctes.indentNames / ctes.indentQueries

`"ctes": { "namePosition": "sameLine" }` (default):

```sql
WITH a AS (
    SELECT Id
    FROM Users
),
b AS (
    SELECT UserId
    FROM Orders
)
SELECT a.Id
FROM a
INNER JOIN b ON b.UserId = a.Id
```

`"ctes": { "namePosition": "nextLine" }`:

```sql
WITH
    a AS (
        SELECT Id
        FROM Users
    )
SELECT Id
FROM a
```

`"ctes": { "namePosition": "nextLine", "indentNames": false }`:

```sql
WITH
a AS (
    SELECT Id
    FROM Users
)
SELECT Id
FROM a
```

`"ctes": { "indentQueries": false }`:

```sql
WITH a AS (
SELECT Id
FROM Users
)
SELECT Id
FROM a
```

## insert.maxLineLength

`"insert": { "maxLineLength": 50 }` sets the limit of the lines with the columns or the values of `INSERT`. The other lines use `maxLineLength`.

```sql
INSERT INTO Users (
    Id,
    Name,
    Kind,
    Status,
    CreatedAt
) VALUES (
    1,
    'A',
    'A',
    1,
    '2026-01-01T00:00:00+09:00'
)
```

## insert.breakSingleLineValuesStatements

`"insert": { "breakSingleLineValuesStatements": "ifWritten" }` (default) and `"maxLineLength": 40`:

```sql
INSERT INTO Users (Id, Name) VALUES (1, 'A')
```

`"insert": { "breakSingleLineValuesStatements": "ifLong" }` and `"maxLineLength": 40`:

```sql
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
```

`"insert": { "breakSingleLineValuesStatements": "ifLong", "breakLists": "always" }` and `"maxLineLength": 40`:

```sql
INSERT INTO Users (
    Id,
    Name
) VALUES (
    1,
    'A'
)
```

## insert.breakLists / insert.columnsPosition / insert.valuesPosition

`"insert": { "breakLists": "ifLong" }` (default) breaks the columns and the values together when one of the lines exceeds `maxLineLength` or `insert.maxLineLength`. `never` keeps long lines.

`"insert": { "breakLists": "ifLong" }` (default):

```sql
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
```

`"insert": { "breakLists": "ifLong" }` and `"maxLineLength": 50`:

```sql
INSERT INTO Users (
    Id,
    Name,
    Kind,
    Status,
    CreatedAt
) VALUES (
    1,
    'A',
    'A',
    1,
    current_timestamp
)
```

`"insert": { "breakLists": "always" }`:

```sql
INSERT INTO Users (
    Id,
    Name
) VALUES (
    1,
    'A'
)
```

`"insert": { "columnsPosition": "nextLine" }`:

```sql
INSERT INTO Users
    (Id, Name)
VALUES (1, 'A')
```

`"insert": { "valuesPosition": "nextLine" }`:

```sql
INSERT INTO Users (Id, Name)
VALUES
    (1, 'A')
```

## insert.breakMultiRowColumns / insert.multiRowColumnsPosition

Two or more rows are put one on each line. These keys are for their columns.

`"insert": { "breakMultiRowColumns": "never" }`:

```sql
INSERT INTO Users (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B')
```

`"insert": { "breakMultiRowColumns": "always" }`:

```sql
INSERT INTO Users (
    Id,
    Name
)
VALUES
    (1, 'A'),
    (2, 'B')
```

`"insert": { "multiRowColumnsPosition": "nextLine" }`:

```sql
INSERT INTO Users
    (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B')
```

## createTable.alignColumnDefinitions

`"createTable": { "alignColumnDefinitions": false }` (default):

```sql
CREATE TABLE Users (
    Id bigint NOT NULL,
    Name varchar(50) NOT NULL DEFAULT '',
    Price numeric(10, 2) DEFAULT 0,
    PRIMARY KEY (Id)
);
```

`"createTable": { "alignColumnDefinitions": true }`:

```sql
CREATE TABLE Users (
    Id     bigint          NOT NULL,
    Name   varchar(50)     NOT NULL  DEFAULT '',
    Price  numeric(10, 2)            DEFAULT 0,
    PRIMARY KEY (Id)
);
```

## directives.break / directives.indent

`"directives": { "break": "ifWritten" }`:

```sql
SELECT Id
FROM Users
WHERE
    Deleted = 0
    /*% if (name is not null) { */ AND Name = /*@ name */'A' /*% } */
ORDER BY Id
```

`"directives": { "indent": true }`:

```sql
SELECT Id
FROM Users
WHERE
    Deleted = 0
    /*% if (name is not null) { */
    AND Name = /*@ name */'A'
    /*% } */
ORDER BY Id
```
