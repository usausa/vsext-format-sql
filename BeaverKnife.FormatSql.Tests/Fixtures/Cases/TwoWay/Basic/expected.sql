SELECT
    Id,
    Name
FROM Users
WHERE
    Deleted = 0
/*% if (name is not null) { */
    AND Name = /*@ name */'abc'
/*% } */
ORDER BY /*# order */Id
LIMIT /*@ limit */10 OFFSET /*@ offset */0
