MERGE INTO Users u
USING (
    SELECT
        /*@ id */1 AS Id,
        /*@ name */'A' AS Name,
        /*@ kind */'A' AS Kind
) s ON u.Id = s.Id
/*% if (remove) { */
WHEN MATCHED AND u.Deleted = 1 THEN
    DELETE
/*% } */
WHEN MATCHED THEN
    UPDATE
    SET
        Name = s.Name
/*% if (kind is not null) { */
        , Kind = s.Kind
/*% } */
WHEN NOT MATCHED THEN
    INSERT (Id, Name, Kind) VALUES (s.Id, s.Name, s.Kind);
