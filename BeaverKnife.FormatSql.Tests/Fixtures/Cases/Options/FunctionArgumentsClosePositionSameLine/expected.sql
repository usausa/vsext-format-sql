SELECT
    coalesce(
        Name,
        'A') AS Name,
    Id
FROM Users
WHERE Kind IN (
    1,
    2
);
