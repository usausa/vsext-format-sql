SELECT *
FROM Users
WHERE
    1 = 1
    /*% if (name is not null) { */ AND Name = /*@ name */'A' /*% } */
    /*% if (kind is not null) { */ AND Kind = /*@ kind */'A' /*% } */
ORDER BY Id
