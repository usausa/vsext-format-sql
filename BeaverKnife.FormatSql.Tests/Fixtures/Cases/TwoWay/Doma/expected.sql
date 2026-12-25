SELECT /*%expand*/*
FROM Users
WHERE
/*%if name != null */
    Name = /* name */'A'
/*%elseif kind != null */
    Kind = /*^ kind */'A'
/*%else*/
    Status = 1
/*%end*/
/*%for id : ids */
    AND Id <> /* id */1
/*%end*/
/*# orderBy */
