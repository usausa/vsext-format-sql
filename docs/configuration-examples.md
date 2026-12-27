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

Statements written on one line stay on one line when they fit in `maxLineLength`.

```sql
SELECT Id, Name FROM Users WHERE Id = 1
```

### Bodies on the next line

Gives the same layout regardless of the line breaks in the input. Only line breaks that no key covers, such as those in the middle of expressions, are kept.

```json
{
  "maxLineLength": 120,
  "breakStatements": "always",
  "breakSubqueries": "multiline",
  "breakCase": "multiline",
  "breakClauseBodies": "always",
  "breakJoinConditions": "always",
  "joinOnPosition": "trailing",
  "breakLimits": "always",
  "breakInsertLists": "always",
  "alignColumnDefinitions": "always"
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
  "breakClauseBodies": "never",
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

### Line breaks of the input

Keeps the line breaks of the input where layouts differ, and formats indentation, spaces and the case of keywords.

```json
{
  "breakSubqueries": "preserve",
  "breakBeforeSubqueries": "preserve",
  "breakParentheses": "preserve",
  "breakCase": "preserve",
  "breakBeforeCase": "preserve",
  "breakClauseBodies": "preserve",
  "breakListItems": "preserve",
  "breakConditions": "preserve",
  "breakJoinTables": "preserve",
  "breakJoinConditions": "preserve",
  "breakLimits": "preserve",
  "breakInsertTables": "preserve",
  "breakInsertColumns": "preserve",
  "breakInsertLists": "preserve",
  "breakWithNames": "preserve",
  "alignColumnDefinitions": "preserve",
  "breakDirectives": "preserve"
}
```

Input:

```sql
select Id, Name
from
  Users
where Status = 1 and Kind in (
    'A', 'B'
  )
order by Name limit 10
```

Result:

```sql
SELECT Id, Name
FROM
    Users
WHERE Status = 1 AND Kind IN (
    'A', 'B'
)
ORDER BY Name
LIMIT 10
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

`"breakStatements": "never"` puts statements that fit in `maxLineLength` on one line.

## breakSubqueries

`"breakSubqueries": "always"` (default):

```sql
SELECT Id
FROM Users
WHERE Id IN (
    SELECT UserId
    FROM Members
    WHERE GroupId = 10
)
```

`"breakSubqueries": "multiline"`:

```sql
SELECT Id
FROM (
    SELECT *
    FROM Users
    WHERE Status = 1
) t
WHERE Id IN (SELECT UserId FROM Members WHERE GroupId = 10)
```

## breakBeforeSubqueries

`"breakBeforeSubqueries": "always"`:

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

`"breakParentheses": "never"` (default):

```sql
SELECT Id
FROM Users
WHERE Kind IN ('A', 'B')
```

`"breakParentheses": "preserve"`:

```sql
SELECT Id
FROM Users
WHERE Kind IN (
    'A',
    'B'
)
```

## breakCase / breakBeforeCase

`"breakCase": "always"` (default):

```sql
UPDATE Users
SET
    Rank = CASE
        WHEN Status = 1 THEN 10
        ELSE 0
    END
```

`"breakCase": "multiline"`:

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

`"breakBeforeCase": "always"`:

```sql
UPDATE Users
SET
    Rank =
        CASE
            WHEN Status = 1 THEN 10
            ELSE 0
        END
```

## breakClauseBodies

`"breakClauseBodies": "multiline"` (default):

```sql
SELECT
    Id,
    Name
FROM Users
WHERE Status = 1
```

`"breakClauseBodies": "always"`:

```sql
SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1
```

`"breakClauseBodies": "never"`:

```sql
SELECT Id,
    Name
FROM Users
WHERE Status = 1
```

## breakListItems / breakConditions

`"breakListItems": "never"` and `"breakConditions": "never"`:

```sql
SELECT Id, Name
FROM Users
WHERE Status = 1 AND Deleted = 0
```

## breakJoinConditions / joinOnPosition

`"breakJoinConditions": "multiline"` (default):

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

`"breakJoinConditions": "never"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN Members m ON m.UserId = u.Id
LEFT JOIN Orders o ON o.UserId = u.Id
    AND o.Deleted = 0
```

## breakJoinTables / indentJoins

`"breakJoinTables": "always"`:

```sql
SELECT u.Id
FROM Users u
INNER JOIN
    Members m ON m.UserId = u.Id
```

`"indentJoins": true`:

```sql
SELECT u.Id
FROM Users u
    INNER JOIN Members m ON m.UserId = u.Id
```

## breakLimits

`"breakLimits": "always"`:

```sql
SELECT Id
FROM Users
ORDER BY Id
LIMIT
    10
OFFSET
    0
```

## breakInsertTables / breakInsertColumns / breakInsertLists

`"breakInsertTables": "never"`, `"breakInsertColumns": "never"` and `"breakInsertLists": "never"` (default):

```sql
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
```

`"breakInsertTables": "always"`:

```sql
INSERT INTO
    Users (Id, Name)
VALUES
    (1, 'A')
```

`"breakInsertColumns": "always"`:

```sql
INSERT INTO Users
    (Id, Name)
VALUES
    (1, 'A')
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

## breakWithNames / indentWithNames / indentWithQueries

`"breakWithNames": "never"` (default):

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

`"breakWithNames": "always"`:

```sql
WITH
    a AS (
        SELECT Id
        FROM Users
    )
SELECT Id
FROM a
```

`"breakWithNames": "always"` and `"indentWithNames": false`:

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

## alignColumnDefinitions

`"alignColumnDefinitions": "never"` (default):

```sql
CREATE TABLE Users (
    Id bigint NOT NULL,
    Name varchar(50) NOT NULL DEFAULT '',
    Price numeric(10, 2) DEFAULT 0,
    PRIMARY KEY (Id)
);
```

`"alignColumnDefinitions": "always"`:

```sql
CREATE TABLE Users (
    Id     bigint          NOT NULL,
    Name   varchar(50)     NOT NULL  DEFAULT '',
    Price  numeric(10, 2)            DEFAULT 0,
    PRIMARY KEY (Id)
);
```

`"preserve"` keeps aligned definitions and single spaces, and realigns the others.

## breakDirectives / indentDirectives

`"breakDirectives": "preserve"`:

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
