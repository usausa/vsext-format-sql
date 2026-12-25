INSERT INTO Users VALUES (1, 'A');
INSERT INTO Users (Id, Name) VALUES (1, 'A'), (2, 'B');
INSERT INTO Users (Id, Name)
VALUES (1, 'A');
INSERT INTO Users DEFAULT VALUES;
INSERT OR REPLACE INTO Users (Id, Name)
VALUES (1, 'A');
INSERT IGNORE INTO Users (Id)
VALUES (1);
INSERT TOP (10) INTO Users WITH (TABLOCK) (Id, Name)
OUTPUT
    inserted.Id,
    inserted.Name
INTO #Ids (Id, Name)
VALUES (1, 'A');
INSERT INTO Users AS u (Id, Name)
VALUES (1, 'A')
ON CONFLICT (Id) WHERE Deleted = 0 DO UPDATE SET
    Name = excluded.Name,
    UpdatedAt = now()
WHERE u.Kind = 1
RETURNING
    u.Id,
    u.Name;
INSERT INTO Users (Id, Name)
VALUES (1, 'A')
ON DUPLICATE KEY UPDATE
    Name = values(Name),
    Rank = Rank + 1;
INSERT INTO Users (Id) VALUES (1) ON CONFLICT DO NOTHING;
INSERT INTO Users SET Id = 1, Name = 'A';
INSERT INTO Logs (Id)
EXEC GetIds @kind = 1;
