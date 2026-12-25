SELECT * FROM Users WHERE Id = /*@ id */1 /*% if (all) { */AND Rank = 1/*% } */;
SELECT *
FROM Users
WHERE
    Status = /*@ status */1
/*% if (name != null) { */
    AND Name = /*@ name */'A'
/*% } */
;
SELECT
    Id,
    Name
FROM Users
WHERE
    Kind = /*@ kind */'A'
    AND Status = /*@ status */1
    AND Rank > /*@ rank */10;
SELECT Id
FROM Users
WHERE
    1 = 1
/*% if (from != null) { */
    AND (
        CreatedAt >= /*@ from */'2026-01-01'
        OR UpdatedAt >= /*@ from */'2026-01-01'
    )
/*% } */
/*% if (name != null) { */
    AND COALESCE(
        DisplayName,
        FirstName,
        /*@ empty */''
    ) LIKE /*@ name */'A%' ESCAPE '\'
/*% } */
;
/*% if (count) { */
SELECT COUNT(*) FROM Users WHERE Name = /*@ name */'A' AND Rank > 10
/*% } */
