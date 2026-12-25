SELECT
    /*@ id */1,
    /* id */ 2,
    /*@ ids */(1, 2)
FROM Users
WHERE
    Id = /*@ id */1
    AND Name = /*@ name */'A  B'
    AND Kind IN /*@ kinds */('A', 'B')
    AND Rank > /*@ rank */10 ;
DELETE FROM Users
WHERE Id = /*@ id */1;
