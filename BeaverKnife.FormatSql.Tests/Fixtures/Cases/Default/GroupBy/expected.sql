SELECT
    Kind,
    count(*) AS Cnt,
    row_number() OVER w AS No
FROM Users
GROUP BY
    Kind,
    Status
HAVING
    count(*) > 1
    AND max(Rank) > 10
WINDOW w AS (PARTITION BY Kind ORDER BY Rank DESC)
ORDER BY
    Cnt DESC NULLS LAST,
    Kind ASC
