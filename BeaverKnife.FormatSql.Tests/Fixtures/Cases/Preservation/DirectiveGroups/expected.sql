SELECT
    CASE
/*% if (a) { */
        WHEN Kind = 1 THEN 'A'
/*% } */
        ELSE 'B'
    END AS Label,
    ROW_NUMBER() OVER (
/*% if (b) { */
        PARTITION BY Kind
/*% } */
        ORDER BY Id
    ) AS No,
    COALESCE(
        Name,
/*% if (c) { */
        Kana,
/*% } */
        ''
    ) AS Name
FROM Users u
LEFT JOIN Members m
    ON m.UserId = u.Id
/*% if (d) { */
    AND m.Deleted = 0
/*% } */
WHERE
    (
        u.Kind = 1
/*% if (e) { */
        OR u.Kind = 2
/*% } */
    )
    AND u.Id IN (
        SELECT UserId
        FROM Owners
/*% if (f) { */
        WHERE GroupId = 1
/*% } */
    )
LIMIT 10
/*% if (g) { */
OFFSET 20
/*% } */
