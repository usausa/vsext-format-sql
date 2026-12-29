INSERT INTO Users (
    Id,
    Name,
    Kind,
    Status,
    CreatedAt,
    UpdatedAt
) VALUES (
    1,
    'A',
    'A',
    1,
    current_timestamp,
    current_timestamp
);
INSERT INTO Users (Id, Name)
VALUES (1, 'A');
SELECT Id FROM Users WHERE Status = 1 AND Id IN (SELECT UserId FROM Members);
