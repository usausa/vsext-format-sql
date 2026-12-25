SELECT
    Price * 2
        + Rank AS Total,
    Name AS UserName,
    Id
FROM Users
WHERE
    Price * 2
        + Rank > 10
    AND Status
        = 1
