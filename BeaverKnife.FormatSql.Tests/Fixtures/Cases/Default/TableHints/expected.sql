SELECT *
FROM Users u WITH (NOLOCK, INDEX (IX_Users_Name))
JOIN Orders (NOLOCK) ON Orders.UserId = u.Id
LEFT JOIN Items i WITH (ROWLOCK, HOLDLOCK) ON i.OrderId = Orders.Id;
SELECT Id
FROM Users WITH (
    INDEX = IX_Users_Name,
    FORCESEEK (IX_Users_Name (Name)),
    UPDLOCK,
    READPAST
)
WHERE Id = 1
OPTION (
    TABLE HINT (Users, INDEX (IX_Users_Name), FORCESEEK),
    USE HINT ('ENABLE_PARALLEL_PLAN_PREFERENCE'),
    MAXRECURSION 10
);
UPDATE u WITH (TABLOCK) SET Name = 'A' FROM Users u;
DELETE FROM Users WITH (TABLOCKX, HOLDLOCK) WHERE Id = 1;
MERGE INTO Users WITH (SERIALIZABLE) AS u
USING Orders AS o ON (o.UserId = u.Id)
WHEN MATCHED THEN
    DELETE;
SELECT j.Id, j.Nolock FROM openjson(@Json) WITH (Id int '$.id', Nolock bit) j;
SELECT coalesce(Nolock, 0) FROM Settings Nolock WHERE Nolock = 1;
