SELECT
    Limit,
    u.Values,
    "select",
    Left(Name, 1) AS Key,
    cast(Date AS timestamp with time zone),
    NULL,
    true
FROM Users AS u
WHERE
    u.Name IS NOT NULL
    AND Kind NOT IN ('and')
    OR NOT Deleted
    AND Rank BETWEEN 1 AND 10
ORDER BY Rank DESC NULLS FIRST;
UPDATE Users
SET
    Output = 1,
    Offset = DEFAULT,
    Status = (Status)
WHERE Id = ANY (@Ids)
