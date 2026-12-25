INSERT INTO Users (
    Id,
    Kind
/*% if (full) { */
    , Name
/*% } */
)
SELECT
    Id,
    CASE
        WHEN Kind = 'A' THEN 1
/*% if (full) { */
        WHEN Kind = 'B' THEN 2
/*% } */
        ELSE 0
    END
/*% if (full) { */
    , Name
/*% } */
FROM Members
WHERE Id IN (
/*% foreach (var id in ids) { */
    /*@ id */1,
/*% } */
    0
)
