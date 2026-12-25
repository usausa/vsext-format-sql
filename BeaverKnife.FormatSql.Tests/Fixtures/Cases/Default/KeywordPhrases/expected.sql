SELECT
    Id,
    Price MOD 10 AS Rest,
    Price DIV 2,
    Created AT TIME ZONE 'Asia/Tokyo',
    overlay(Name PLACING '*' FROM 2 FOR 3),
    trim(BOTH '-' FROM Name),
    count(ALL Kind),
    Price Mod,
    Mod(Price, 10),
    Any
FROM Users
WHERE
    Id = ANY (@Ids)
    AND Price > ALL (
        SELECT Price
        FROM Orders
    )
    AND Name LIKE SOME (@Names)
    AND Name SOUNDS LIKE 'smith'
    AND (Started, Ended) OVERLAPS (@Start, @End)
    AND MATCH (Name, Memo) AGAINST ('sql' IN BOOLEAN MODE)
    AND Price BETWEEN SYMMETRIC 10 AND 1
GROUP BY
    ROLLUP (Kind, Rank),
    GROUPING SETS ((Kind), CUBE (Rank, Status), ());
SELECT Kind, count(*) FROM Users GROUP BY Kind WITH ROLLUP;
SELECT
    p.Name,
    p.[2025],
    p.[2026]
FROM (
    SELECT
        Name,
        Year,
        Price
    FROM Orders
) o PIVOT (sum(Price) FOR Year IN ([2025], [2026])) AS p;
SELECT *
FROM Orders TABLESAMPLE BERNOULLI (10) REPEATABLE (1)
CROSS JOIN unnest(@Ids) WITH ORDINALITY AS i (Id, Rank);
SELECT
    u.Id,
    u.Name
FROM Users FOR SYSTEM_TIME AS OF @Date u
JOIN Orders FOR SYSTEM_TIME FROM @Start TO @End o ON o.UserId = u.Id;
SELECT first_value(Price) IGNORE NULLS OVER (
    PARTITION BY Kind
    ORDER BY Id
    ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW EXCLUDE TIES
)
FROM Orders;
SELECT
    Id,
    Name
FROM Members
START WITH ParentId IS NULL
CONNECT BY NOCYCLE PRIOR Id = ParentId
ORDER SIBLINGS BY Name;
SELECT Id
FROM Users u
JOIN Orders Pivot ON u.Id = Pivot.Id
OPTION (HASH GROUP, LOOP JOIN, OPTIMIZE FOR (@Id UNKNOWN), RECOMPILE);
SELECT
    Id,
    Name
FROM Users
FOR XML PATH('User'), ROOT('Users'), TYPE, ELEMENTS XSINIL;
SELECT Id FROM Users WHERE Id = 1 LOCK IN SHARE MODE;
INSERT INTO Users (Id, Name) OVERRIDING SYSTEM VALUE VALUES (1, 'A');
DELETE FROM Users WHERE CURRENT OF UserCursor
