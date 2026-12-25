DELETE FROM Users
USING
    Members m,
    Orders o
WHERE
    m.UserId = Users.Id
    AND o.UserId = Users.Id
RETURNING Users.Id;
DELETE TOP (10) FROM Users
OUTPUT deleted.Id
INTO @Ids
WHERE Status = 0;
DELETE Users
WHERE Status = 0
