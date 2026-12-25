INSERT INTO Users (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B')
ON CONFLICT (Id) DO UPDATE SET Name = EXCLUDED.Name
