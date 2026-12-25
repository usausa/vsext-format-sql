;WITH a AS (
    SELECT Id
    FROM Users
)
SELECT Id
FROM a;
WITH a AS (
    SELECT Id
    FROM Users
    WHERE Kind = 1
)
UPDATE Users
SET Deleted = 1
WHERE Id IN (
    SELECT Id
    FROM a
);
WITH a (Id, Name) AS MATERIALIZED (
    SELECT
        Id,
        Name
    FROM Users
),
b AS NOT MATERIALIZED (
    VALUES
        (1),
        (2)
)
DELETE FROM Users
USING a
WHERE a.Id = Users.Id;
WITH moved AS (
    DELETE FROM Users
    WHERE Deleted = 1
    RETURNING
        Id,
        Name
)
INSERT INTO Logs (Id, Name)
SELECT
    Id,
    Name
FROM moved;
WITH RECURSIVE t AS (
    SELECT Id
    FROM Groups
    WHERE ParentId IS NULL
    UNION ALL
    SELECT g.Id
    FROM Groups g
    INNER JOIN t ON t.Id = g.ParentId
) SEARCH DEPTH FIRST BY Id, ParentId SET Ordering CYCLE Id SET IsCycle USING Path
SELECT Id
FROM t
ORDER BY Ordering;
SELECT Id
FROM (
    WITH a AS (
        SELECT Id
        FROM Users
    )
    SELECT Id
    FROM a
) x
WHERE x.Id = 1;
WITH a AS (WITH b AS (SELECT Id FROM Users) SELECT Id FROM b) SELECT Id FROM a;
WITH XMLNAMESPACES ('urn:a' AS a, DEFAULT 'urn:b'),
u AS (
    SELECT Id
    FROM Users
)
SELECT Id
FROM u
FOR XML PATH('user')
