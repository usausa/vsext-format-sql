SELECT Id
FROM Users
WHERE
    Rank BETWEEN 1 AND 10 AND
    Status = 1 -- 状態
    AND Kind = 'A' OR
    Deleted = 0
