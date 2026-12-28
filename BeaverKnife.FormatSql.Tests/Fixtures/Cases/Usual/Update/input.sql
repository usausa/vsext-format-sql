UPDATE
    Users
SET
    Name = /*@ name */'A',
    Rank = Rank + 1
WHERE
    Id = /*@ id */1
RETURNING
    Id
