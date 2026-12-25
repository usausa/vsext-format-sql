WITH a AS (
    SELECT Id
    FROM Users
    WHERE
        Status = /*@ status */1
/*% if (name is not null) { */
        AND Name = /*@ name */'A'
/*% } */
)
/*% if (all) { */
, b AS (
    SELECT Id
    FROM Members
)
/*% } */
SELECT Id
FROM a
/*% if (all) { */
UNION ALL
SELECT Id
FROM b
/*% } */
ORDER BY Id
