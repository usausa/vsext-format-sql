UPDATE Users u
SET Name = m.Name
FROM Members m
WHERE
    m.UserId = u.Id
    AND m.Deleted = 0
RETURNING
    u.Id,
    u.Name;
UPDATE OR REPLACE Users
SET (Name, Kind) = ('A', 'B')
WHERE Id = 1
