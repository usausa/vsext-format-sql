SELECT Id FROM Users UNION SELECT Id FROM Members;
SELECT Id
FROM Users
UNION ALL
SELECT Id
FROM Members
EXCEPT
SELECT Id
FROM Owners
INTERSECT
SELECT Id
FROM Groups
ORDER BY Id;
SELECT Id
FROM Users
MINUS
SELECT Id
FROM Members;
(SELECT Id FROM Users) UNION ALL (SELECT Id FROM Members) ORDER BY Id LIMIT 10;
SELECT u.Id
FROM Users u
WHERE u.Id IN (
    SELECT Id
    FROM Members
    UNION
    SELECT Id
    FROM Owners
);
SELECT Id FROM (SELECT Id FROM Users UNION ALL SELECT Id FROM Members) x;
(
    (
        SELECT Id
        FROM Users
    )
    UNION
    (
        SELECT Id
        FROM Members
    )
)
EXCEPT
SELECT Id
FROM Owners;
SELECT Id
FROM Users
UNION DISTINCT
(
    SELECT Id
    FROM Members
    ORDER BY Id
    LIMIT 1
)
