MERGE INTO Users u
USING Members s ON
    u.Id = s.Id
    AND u.Kind = s.Kind
WHEN MATCHED AND s.Deleted = 1 THEN
    DELETE
WHEN MATCHED THEN
    UPDATE
    SET
        Name = s.Name,
        Rank = s.Rank
WHEN NOT MATCHED THEN
    INSERT (
        Id,
        Name,
        Kind
    ) VALUES (
        s.Id,
        s.Name,
        s.Kind
    );
