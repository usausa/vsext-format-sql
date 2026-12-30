MERGE INTO Users u
USING (
    SELECT
        /*@ id */1 AS Id,
        /*@ name */'A' AS Name
    ) s ON
    (
        u.Id = s.Id
    )
WHEN MATCHED THEN
    UPDATE
    SET
        Name = s.Name
WHEN NOT MATCHED THEN
    INSERT
    VALUES (
        s.Id,
        s.Name
    );
