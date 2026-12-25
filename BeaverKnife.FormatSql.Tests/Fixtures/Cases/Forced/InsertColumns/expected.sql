INSERT INTO Users (
    Id,
    Name
) VALUES (
    /*@ id */1,
    /*@ name */'A'
)
ON CONFLICT (Id) DO NOTHING
