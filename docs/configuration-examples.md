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
  "breakStatements": "always",
  "breakCase": "ifMultiple",
  "clauseBodyPosition": "nextLine",
  "breakJoinConditions": "always",
  "joinOnPosition": "trailing",
  "limitValuePosition": "nextLine",
  "breakInsertLists": "always",
  "alignColumnDefinitions": true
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
  "clauseBodyPosition": "sameLine",
  "commaPosition": "leading",
  "indentJoins": true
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
  "breakJoinConditions": "always",
  "breakSubqueries": "ifWritten",
  "breakCase": "ifWritten",
  "breakParentheses": "ifWritten",
  "clauseBodyPosition": "nextLine",
  "limitValuePosition": "nextLine",
  "functionClosePosition": "sameLine",
  "parenthesisContentPosition": "sameLine",
  "parenthesisClosePosition": "sameLine",
  "derivedTableClosePosition": "inner",
  "joinOnPosition": "trailing",
  "alignColumnDefinitions": true,
  "alignParenthesisContent": true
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

## keywordCase / functionCase / dataTypeCase / identifierCase

Input:

```sql
select Count(*), cast(Price as Integer) from Users where Deleted = false
```

`"keywordCase": "upper"` (default):

```sql
SELECT Count(*), cast(Price AS Integer) FROM Users WHERE Deleted = false
```

`"functionCase": "upper"` and `"dataTypeCase": "upper"`:

```sql
SELECT COUNT(*), CAST(Price AS INTEGER) FROM Users WHERE Deleted = false
```

`"keywordCase": "lower"` and `"identifierCase": "lower"`:

```sql
select Count(*), cast(price as Integer) from users where deleted = false
```

## extraKeywords / ignoredKeywords

Input:

```sql
select Id from Users where Deleted = false order by Id
```

`"extraKeywords": [ "TRUE", "FALSE" ]`:

```sql
SELECT Id FROM Users WHERE Deleted = FALSE ORDER BY Id
```

`"ignoredKeywords": [ "ORDER", "BY" ]`:

```sql
SELECT Id FROM Users WHERE Deleted = false order by Id
```

## breakStatements

Input:

```sql
SELECT Id, Name FROM Users WHERE Status = 1
```

`"breakStatements": "always"`:

```sql
SELECT
    Id,
    Name
FROM Users
WHERE Status = 1
```

`"breakStatements": "ifLong"` puts statements that fit in `maxLineLength` on one line.

## clauseBodyPosition

`"clauseBodyPosition": "ifMultiline"` (default):

```sql
SELECT
    Id,
    Name
FROM Users
WHERE Status = 1
```

`"clauseBodyPosition": "nextLine"`:

```sql
SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1
```

`"clauseBodyPosition": "sameLine"`:

```sql
SELECT Id,
    Name
FROM Users
WHERE Status = 1
```

## limitValuePosition

`"limitValuePosition": "nextLine"`:

```sql
SELECT Id
FROM Users
ORDER BY Id
LIMIT
    10
OFFSET
    0
```

## breakListItems / breakConditions

`"breakListItems": "ifLong"` and `"breakConditions": "ifLong"`:

```sql
SELECT Id, Name
FROM Users
WHERE Status = 1 AND Deleted = 0
```

## commaPosition / logicalOperatorPosition

`"commaPosition": "leading"`:

```sql
SELECT
    Id
    , Name
FROM Users
```

`"logicalOperatorPosition": "trailing"`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1 AND
    Deleted = 0
```

## breakJoinConditions / joinOnPosition

`"breakJoinConditions": "ifMultiline"` (default):

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
```

`"breakJoinConditions": "always"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m
    ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
```

`"breakJoinConditions": "always"` and `"joinOnPosition": "trailing"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON
    m.UserId = u.Id
LEFT JOIN Orders o ON
    o.UserId = u.Id
    AND o.Deleted = 0
```

`"breakJoinConditions": "ifLong"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o ON o.UserId = u.Id
    AND o.Deleted = 0
```

## indentJoins

`"indentJoins": true`:

```sql
SELECT u.Id
FROM Users u
    INNER JOIN Members m ON m.UserId = u.Id
```

## breakSubqueries

Input:

```sql
SELECT Id
FROM (
  SELECT * FROM Users WHERE Status = 1) t
WHERE Id IN (SELECT UserId FROM Members)
```

`"breakSubqueries": "always"` (default):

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

`"breakSubqueries": "ifWritten"`:

```sql
SELECT Id
FROM (
    SELECT *
    FROM Users
    WHERE Status = 1
) t
WHERE Id IN (SELECT UserId FROM Members)
```

`"breakSubqueries": "ifLong"`:

```sql
SELECT Id
FROM (SELECT * FROM Users WHERE Status = 1) t
WHERE Id IN (SELECT UserId FROM Members)
```

## subqueryOpenPosition

`"subqueryOpenPosition": "nextLine"`:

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

## derivedTableClosePosition

`"derivedTableClosePosition": "inner"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN (
    SELECT UserId
    FROM Orders
    GROUP BY UserId
    ) o ON o.UserId = u.Id
```

## withNamePosition / indentWithNames / indentWithQueries

`"withNamePosition": "sameLine"` (default):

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

`"withNamePosition": "nextLine"`:

```sql
WITH
    a AS (
        SELECT Id
        FROM Users
    )
SELECT Id
FROM a
```

`"withNamePosition": "nextLine"` and `"indentWithNames": false`:

```sql
WITH
a AS (
    SELECT Id
    FROM Users
)
SELECT Id
FROM a
```

`"indentWithQueries": false`:

```sql
WITH a AS (
SELECT Id
FROM Users
)
SELECT Id
FROM a
```

## breakCase / casePosition

`"breakCase": "always"` (default):

```sql
UPDATE Users
SET
    Rank = CASE
        WHEN Status = 1 THEN 10
        ELSE 0
    END
```

`"breakCase": "ifMultiple"`:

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

`"casePosition": "nextLine"`:

```sql
UPDATE Users
SET
    Rank =
        CASE
            WHEN Status = 1 THEN 10
            ELSE 0
        END
```

## breakParentheses

Input:

```sql
SELECT Id
FROM Users
WHERE Kind IN (
    'A',
    'B'
)
```

`"breakParentheses": "ifLong"` (default):

```sql
SELECT Id
FROM Users
WHERE Kind IN ('A', 'B')
```

`"breakParentheses": "ifWritten"`:

```sql
SELECT Id
FROM Users
WHERE Kind IN (
    'A',
    'B'
)
```

## functionClosePosition

The results below are with `"breakParentheses": "ifWritten"`.

`"functionClosePosition": "nextLine"` (default):

```sql
SELECT
    Id,
    COALESCE(
        Name,
        'A'
    ) AS Name
FROM Users
```

`"functionClosePosition": "sameLine"`:

```sql
SELECT
    Id,
    COALESCE(
        Name,
        'A') AS Name
FROM Users
```

`)` is put on the next line when the last argument has a line comment or a directive line behind it.

## parenthesisContentPosition / parenthesisClosePosition / alignParenthesisContent

These keys are for conditions in parentheses and `(CASE ... END)`. The content of the other parentheses, such as arguments and `IN` lists, is put on the next line.

The results below are with `"breakParentheses": "ifWritten"`.

`"parenthesisContentPosition": "nextLine"` and `"parenthesisClosePosition": "nextLine"` (default):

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

`"parenthesisContentPosition": "sameLine"`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
        OR Kind = 'B'
    )
```

`"parenthesisContentPosition": "sameLine"` and `"parenthesisClosePosition": "sameLine"`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
        OR Kind = 'B')
```

`"parenthesisContentPosition": "sameLine"`, `"parenthesisClosePosition": "sameLine"` and `"alignParenthesisContent": true`:

```sql
SELECT Id
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A'
         OR Kind = 'B')
```

`"parenthesisContentPosition": "ifMultiple"` and `"parenthesisClosePosition": "ifWritten"`:

`ifMultiple` puts conditions joined by `AND` / `OR` on the next line. `ifWritten` keeps the line break before `)`.

```sql
SELECT Id
FROM Users
WHERE
    (
        Kind = 'A'
        OR Kind = 'B'
    )
    AND (
        Rank > 10
        OR Price > 100)
    AND (Id IN (
        1,
        2
    ))
```

## addConditionParentheses

Existing parentheses are kept. Conditions that start with `NOT` or `EXISTS`, and conditions without a comparison, are not changed.

`"addConditionParentheses": "never"` (default):

```sql
SELECT Id
FROM Users
WHERE
    IsActive = 1
    AND (Value1 > 0 OR Value2 > 0)
```

`"addConditionParentheses": "ifOr"`:

```sql
SELECT Id
FROM Users
WHERE
    IsActive = 1
    AND ((Value1 > 0) OR (Value2 > 0))
```

`"addConditionParentheses": "always"`:

```sql
SELECT Id
FROM Users
WHERE
    (IsActive = 1)
    AND ((Value1 > 0) OR (Value2 > 0))
```

## maxInsertLineLength

`"maxInsertLineLength": 50` sets the limit of the lines with the columns or the values of `INSERT`. The other lines use `maxLineLength`.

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

## breakInsertStatements

`"breakInsertStatements": "ifWritten"` (default) and `"maxLineLength": 40`:

```sql
INSERT INTO Users (Id, Name) VALUES (1, 'A')
```

`"breakInsertStatements": "ifLong"` and `"maxLineLength": 40`:

```sql
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
```

`"breakInsertStatements": "ifLong"`, `"breakInsertLists": "always"` and `"maxLineLength": 40`:

```sql
INSERT INTO Users (
    Id,
    Name
) VALUES (
    1,
    'A'
)
```

## breakInsertLists / insertColumnsPosition / insertValuesPosition

`"breakInsertLists": "ifLong"` (default) breaks the columns and the values together when one of the lines exceeds `maxLineLength` or `maxInsertLineLength`. `never` keeps long lines.

`"breakInsertLists": "ifLong"` (default):

```sql
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
```

`"breakInsertLists": "ifLong"` and `"maxLineLength": 50`:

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

`"breakInsertLists": "always"`:

```sql
INSERT INTO Users (
    Id,
    Name
) VALUES (
    1,
    'A'
)
```

`"insertColumnsPosition": "nextLine"`:

```sql
INSERT INTO Users
    (Id, Name)
VALUES (1, 'A')
```

`"insertValuesPosition": "nextLine"`:

```sql
INSERT INTO Users (Id, Name)
VALUES
    (1, 'A')
```

## breakInsertMultiRowColumns / insertMultiRowColumnsPosition

Two or more rows are put one on each line. These keys are for their columns.

`"breakInsertMultiRowColumns": "never"`:

```sql
INSERT INTO Users (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B')
```

`"breakInsertMultiRowColumns": "always"`:

```sql
INSERT INTO Users (
    Id,
    Name
)
VALUES
    (1, 'A'),
    (2, 'B')
```

`"insertMultiRowColumnsPosition": "nextLine"`:

```sql
INSERT INTO Users
    (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B')
```

## alignColumnDefinitions

`"alignColumnDefinitions": false` (default):

```sql
CREATE TABLE Users (
    Id bigint NOT NULL,
    Name varchar(50) NOT NULL DEFAULT '',
    Price numeric(10, 2) DEFAULT 0,
    PRIMARY KEY (Id)
);
```

`"alignColumnDefinitions": true`:

```sql
CREATE TABLE Users (
    Id     bigint          NOT NULL,
    Name   varchar(50)     NOT NULL  DEFAULT '',
    Price  numeric(10, 2)            DEFAULT 0,
    PRIMARY KEY (Id)
);
```

## breakDirectives / indentDirectives

`"breakDirectives": "ifWritten"`:

```sql
SELECT Id
FROM Users
WHERE
    Deleted = 0
    /*% if (name is not null) { */ AND Name = /*@ name */'A' /*% } */
ORDER BY Id
```

`"indentDirectives": true`:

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
