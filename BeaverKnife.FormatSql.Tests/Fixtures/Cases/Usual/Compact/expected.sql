SELECT
    *
FROM
    Users
WHERE
    Kind = /*@ kind */'A'
    AND Deleted = 0
ORDER BY
    Kind,
    Id
LIMIT
    /*@ limit */10
OFFSET
    /*@ offset */0
