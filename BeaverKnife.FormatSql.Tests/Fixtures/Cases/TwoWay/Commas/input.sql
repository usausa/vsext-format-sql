UPDATE Users SET
    /*% if (name is not null) { */
    Name = /*@ name */'A',
    /*% } */
    UpdatedAt = CURRENT_TIMESTAMP
    /*% if (kind is not null) { */
    , Kind = /*@ kind */'A'
    /*% } */
WHERE Id = /*@ id */1
