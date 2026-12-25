WITH RECURSIVE t (Id, ParentId, Depth) AS (
    SELECT
        Id,
        ParentId,
        1
    FROM Groups
    WHERE ParentId IS NULL
    UNION ALL
    SELECT
        g.Id,
        g.ParentId,
        t.Depth + 1
    FROM Groups g
    INNER JOIN t ON t.Id = g.ParentId
)
SELECT Id
FROM t
ORDER BY Depth
