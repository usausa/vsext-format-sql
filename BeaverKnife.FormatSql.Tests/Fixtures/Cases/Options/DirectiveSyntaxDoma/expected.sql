SELECT /*%expand*/*
FROM Users
WHERE
/*%if name != null */
    Name = /* name */'A'
/*%end*/
/*%if kind != null */
    AND Kind = /* kind */'A'
/*%end*/
ORDER BY Id
