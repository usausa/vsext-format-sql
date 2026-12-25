SELECT
    Id Output,
    Name as UserName,
    cast(Id as int)
FROM Users
ORDER BY
    Id asc,
    Name DESC
