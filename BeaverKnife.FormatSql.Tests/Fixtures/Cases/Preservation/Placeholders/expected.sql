SELECT
    Id,
    %(from)s AS Name,
    Rank % 10
FROM Users
WHERE
    Id = %s
    AND Name LIKE %(select)s
    AND Kind IN (%s, %s)
ORDER BY Id
LIMIT %s OFFSET %(offset)s;
INSERT INTO Users (Id, Name) VALUES (%s, %(name)s);
INSERT INTO Users (Id, Name) VALUES %s
