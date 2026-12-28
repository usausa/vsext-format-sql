INSERT INTO Users (
    Id,
    Name,
    Kind,
    Status,
    Price,
    Rank,
    CreatedAt,
    UpdatedAt,
    Remarks,
    Deleted
) VALUES (
    1,
    'A',
    'A',
    1,
    100,
    1,
    current_timestamp,
    current_timestamp,
    '',
    0
);
INSERT INTO Users (Id, Name, Kind, Status, Price, Rank, CreatedAt, UpdatedAt)
SELECT
    Id,
    Name,
    Kind,
    Status,
    Price,
    Rank,
    CreatedAt,
    UpdatedAt
FROM Members;
INSERT INTO Users (Id, Name, Kind)
VALUES (1, 'A', 1)
ON CONFLICT (Id) DO UPDATE SET
    Name = excluded.Name,
    Kind = excluded.Kind,
    UpdatedAt = current_timestamp;
MERGE INTO Users u
USING Members m
    ON u.Id = m.Id
    AND u.Kind = m.Kind
    AND u.Status = m.Status
    AND u.Deleted = m.Deleted
WHEN MATCHED
    AND m.UpdatedAt > u.UpdatedAt
    AND m.Deleted = 0
    AND u.Deleted = 0
THEN
    UPDATE
    SET
        Name = m.Name,
        Kind = m.Kind,
        Status = m.Status,
        UpdatedAt = m.UpdatedAt;
WITH a AS (
    SELECT
        Id,
        Name,
        Kind,
        Status,
        Price,
        Rank
    FROM Users
    WHERE
        Deleted = 0
        AND Kind = 1
        AND Status = 1
)
SELECT
    Id,
    Name
FROM a;
SELECT
    Id,
    Name
FROM Users
WHERE
    Deleted = 0
    AND Kind = 1
UNION ALL
SELECT
    Id,
    Name
FROM Members
WHERE Deleted = 0
