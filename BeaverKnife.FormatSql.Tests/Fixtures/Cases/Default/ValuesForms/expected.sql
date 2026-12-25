VALUES (1, 'a');
VALUES (1, 'a'), (2, 'b');
VALUES (1, 'a')
ORDER BY 1;
SELECT * FROM (VALUES (1, 'a'), (2, 'b')) AS v (Id, Name);
SELECT v.Id
FROM (
    VALUES (1, 'a')
) AS v (Id, Name)
INNER JOIN Users u ON u.Id = v.Id;
SELECT Id
FROM Users
UNION ALL
VALUES
    (1),
    (2);
SELECT Id FROM Users WHERE Id IN (VALUES (1), (2)) ORDER BY Id LIMIT 10
