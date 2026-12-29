INSERT INTO Users (
    Id,
    Name
) VALUES (
    /*@ id */1,
    /*@ name */'A'
)
ON CONFLICT (Id) DO UPDATE SET
    Name = EXCLUDED.Name,
    UpdatedAt = CURRENT_TIMESTAMP
RETURNING
    Id
