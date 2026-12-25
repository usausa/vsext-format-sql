SELECT *
FROM Users
WHERE
    1 = 1
/*% if (name is not null) { */
    AND Name = /*@ name */'A'
/*% } */
/*% foreach (var id in ids) { */
    AND Id <> /*@ id */1
/*% } */
ORDER BY /*# order */Id
