INSERT INTO
    Users
    (Id, Name)
VALUES
    (1, 'A');
INSERT INTO
    Users (Id, Name)
VALUES
    (1, 'A');
INSERT INTO Users
    (Id, Name)
VALUES (1, 'A');
INSERT INTO Users (Id, Name) VALUES
    (1, 'A');
INSERT INTO Users (Id, Name) VALUES (1, 'A')
ON CONFLICT (Id) DO NOTHING;
INSERT INTO Users (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B');
INSERT INTO Users (Id, Name) VALUES (1, 'A');
MERGE INTO
    Users u
USING Members m ON u.Id = m.Id
WHEN NOT MATCHED THEN
    INSERT
        (Id)
    VALUES (m.Id)
