MERGE INTO Users u
USING Members s
    ON u.Id = s.Id
    AND u.Kind = s.Kind
WHEN MATCHED
    AND s.UpdatedAt > u.UpdatedAt
    AND s.Status = 1
    AND u.Deleted = 0
    AND u.Kind = s.Kind
THEN
    UPDATE
    SET
        Name = s.Name,
        Rank = s.Rank
WHEN NOT MATCHED THEN
    INSERT (Id, Name, Kind)
    VALUES (s.Id, s.Name, s.Kind)
WHEN NOT MATCHED BY SOURCE THEN
    DELETE
OUTPUT
    $action,
    inserted.Id
INTO @log;
