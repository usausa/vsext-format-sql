INSERT INTO
    Logs
SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1
