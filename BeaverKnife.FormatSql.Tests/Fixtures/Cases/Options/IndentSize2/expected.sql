SELECT
  Id,
  Name
FROM Users
WHERE
  Status = 1
  AND Price * 2
    > 10
