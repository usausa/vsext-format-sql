SELECT Id, Name, Kind
FROM Users
GROUP BY
    Id,
    Name,
    Kind
ORDER BY Id, Name
