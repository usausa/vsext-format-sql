(
    SELECT Id
    FROM Users
    WHERE Status = /*@ status */1
    ORDER BY Id
    LIMIT /*@ limit */10
)
/*% if (all) { */
UNION ALL
(
    SELECT Id
    FROM Members
    ORDER BY Id
    LIMIT /*@ limit */10
)
/*% } */
ORDER BY Id
