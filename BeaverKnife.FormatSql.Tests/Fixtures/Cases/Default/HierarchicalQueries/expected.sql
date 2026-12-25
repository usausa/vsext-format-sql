SELECT
    Id,
    Name
FROM Members
START WITH ParentId IS NULL
CONNECT BY PRIOR Id = ParentId;
SELECT
    m.Id,
    m.Name,
    level
FROM Members m
JOIN Groups g ON g.Id = m.GroupId
WHERE
    m.Status = 1
    AND g.Kind = 2
START WITH
    m.ParentId IS NULL
    AND m.Rank = 1
CONNECT BY NOCYCLE
    PRIOR m.Id = m.ParentId
    AND level <= 5
ORDER SIBLINGS BY
    m.Name,
    m.Id;
SELECT Name
FROM Members
CONNECT BY PRIOR Id = ParentId
START WITH Id = @Id
ORDER BY level;
SELECT
    lpad(' ', level) || Name,
    CONNECT_BY_ROOT Name,
    sys_connect_by_path(Name, '/')
FROM Members
START WITH Id IN (
    SELECT RootId
    FROM Roots
)
CONNECT BY PRIOR Id = ParentId;
SELECT Start, Connect FROM Start WHERE Connect = 1 ORDER BY Start;
