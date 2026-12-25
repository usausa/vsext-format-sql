SELECT
    Id,
    COUNT(*) AS Count,
    LEFT(Name, 10) Left,
    dbo.GetName(Id),
    Data.value('(/a)[1]', 'int'),
    CONVERT(varchar(10), GETDATE(), 112),
    CASE
        WHEN ROW_NUMBER() OVER (
            PARTITION BY Kind
            ORDER BY Id
        ) = 1 THEN CURRENT_TIMESTAMP
    END
FROM Users u (NOLOCK)
CROSS APPLY STRING_SPLIT(u.Tags, ',') Tags
JOIN Orders AS Orders (Id, Name) ON COALESCE(u.Id, 0) = Orders.Id
WHERE
    LOWER(Name) = /*@ name */'a'
    AND Created > SYSDATE - interval DAYS(Id) day
HAVING SUM(Price) > 0;
INSERT INTO Logs (Id, Date) VALUES (NEWID(), DATE('2026-01-01'));
CREATE TABLE Items (
    Id int DEFAULT NEXT(1),
    Created timestamp DEFAULT CURRENT_TIMESTAMP,
    CHECK (LENGTH(Name) > 0)
);
CREATE INDEX IX_Items ON Items (LOWER(Name), Name(10));
