SELECT u.Id
    , u.Name
FROM Users u
    INNER JOIN Members m ON m.UserId = u.Id
WHERE u.Status = 1
    AND m.Deleted = 0
