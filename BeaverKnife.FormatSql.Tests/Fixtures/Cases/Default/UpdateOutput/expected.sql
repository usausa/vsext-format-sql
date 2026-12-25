UPDATE TOP (10) Users
SET
    Name = 'A',
    Rank += 1
OUTPUT
    inserted.Id,
    deleted.Name
INTO @Changes
WHERE Status = 1
