WITH
    a AS (
        SELECT Id
        FROM Users
    ),
    b AS (
        SELECT Id
        FROM Members
    )
SELECT Id
FROM a;
WITH a AS (
    SELECT Id
    FROM Users
),
b AS (
    SELECT Id
    FROM Members
)
SELECT Id
FROM a;
INSERT INTO Logs (Id)
WITH
    a AS (
        SELECT Id
        FROM Users
    )
SELECT Id
FROM a
