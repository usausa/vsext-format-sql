SELECT Id
FROM Users
WHERE
    Kind IN /*@ kinds */('A', 'B')
    AND CreatedAt >= /*@ from */'2026-01-01 00:00:00'
    AND Rank > /*@ rank */-1
    AND Name = /*@ name */ 'A'
    AND Score = /*@ score */1 ::int
    AND /*@ all */1=1
LIMIT /*@ limit */10 ;
DELETE FROM Users WHERE Id = /*@ id */1;
