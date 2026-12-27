SELECT
    Id,
    Name,
    sum(Price) AS Total,
    count (*),
    Rank+1,
    Rank + 1,
    Rank*-1,
    coalesce(Kind, 'A')||'B'
FROM Users
WHERE
    Id = 1
    AND Rank >= 10
    AND Price <> -1
    AND Kind IN ('A', 'B')
    AND (Status = 1)
    AND Name LIKE 'A%';
