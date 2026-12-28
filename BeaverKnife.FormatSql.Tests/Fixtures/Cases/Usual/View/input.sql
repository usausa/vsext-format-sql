CREATE VIEW ActiveUsers AS
SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1;
