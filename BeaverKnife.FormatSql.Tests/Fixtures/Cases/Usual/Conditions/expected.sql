SELECT
    COUNT(*)
FROM
    Users
WHERE
    Deleted = 0
    AND (Rank > 10 OR Price > 100 OR Status IS NULL)
    AND ((/*@ kind */'A' IS NULL) OR (Kind = /*@ kind */'A'))
    AND (
        (Kind = 'A' AND Status = 1 AND Rank > 10 AND Price > 100)
        OR (Kind = 'B' AND Status = 2 AND Rank > 20 AND Price > 200)
        OR Remarks IS NOT NULL
    )
