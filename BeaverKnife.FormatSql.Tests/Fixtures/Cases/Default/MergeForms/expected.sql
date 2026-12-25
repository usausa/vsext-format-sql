MERGE Users AS u USING Members AS m ON u.Id = m.Id WHEN MATCHED THEN DELETE;
MERGE TOP (10) INTO dbo.Users WITH (HOLDLOCK) AS u
USING (
    VALUES
        (1, 'A'),
        (2, 'B')
) AS s (Id, Name) ON (u.Id = s.Id)
WHEN MATCHED AND u.Name <> s.Name AND u.Deleted = 0 THEN
    UPDATE SET u.Name = s.Name
WHEN NOT MATCHED BY TARGET THEN
    INSERT (Id, Name) VALUES (s.Id, s.Name)
WHEN NOT MATCHED BY SOURCE AND u.Kind = 1 THEN
    DELETE
OUTPUT
    $action,
    inserted.Id
INTO @log
OPTION (RECOMPILE);
MERGE INTO Users u
USING Members m ON u.Id = m.Id
WHEN MATCHED THEN
    DO NOTHING
WHEN NOT MATCHED THEN
    INSERT DEFAULT VALUES
RETURNING
    merge_action(),
    u.Id;
MERGE INTO Users u
USING Members m ON (u.Id = m.Id)
WHEN MATCHED THEN
    UPDATE
    SET
        u.Name = m.Name,
        u.Rank = m.Rank
    WHERE m.Deleted = 0
    DELETE
    WHERE u.Deleted = 1
WHEN NOT MATCHED THEN
    INSERT (Id, Name, Kind)
    VALUES (m.Id, m.Name, m.Kind)
    WHERE m.Deleted = 0;
WITH s AS (
    SELECT Id
    FROM Members
    WHERE Kind = 1
)
MERGE INTO Users u
USING s ON u.Id = s.Id
WHEN MATCHED THEN
    UPDATE SET Kind = 1
