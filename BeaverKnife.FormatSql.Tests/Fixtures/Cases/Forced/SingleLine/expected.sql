SELECT
    COUNT(*)
FROM
    Users;
SELECT
    *
FROM
    Users
WHERE
    Id IN (
        SELECT
            UserId
        FROM
            Members
    )
ORDER BY
    Id;
DELETE FROM
    Users
WHERE
    Id = /*@ id */1;
