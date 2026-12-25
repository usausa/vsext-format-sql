(
    SELECT Id
    FROM Users
    ORDER BY Id
    LIMIT 10
)
UNION ALL
(
    SELECT Id
    FROM Members
    ORDER BY Id
    LIMIT 10
)
ORDER BY Id
