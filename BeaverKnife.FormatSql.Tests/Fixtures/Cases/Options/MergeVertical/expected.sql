MERGE INTO Users u
USING Members s ON (
    u.Id = s.Id
    AND u.Kind = s.Kind
)
WHEN MATCHED THEN
    UPDATE
    SET
        Name = s.Name
WHEN NOT MATCHED THEN
    INSERT (
        Id,
        Name
    ) VALUES (
        s.Id,
        s.Name
    );
