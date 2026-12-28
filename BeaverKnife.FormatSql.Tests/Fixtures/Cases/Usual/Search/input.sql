SELECT
    *
FROM
    Users
WHERE
    1 = 1
/*% if (IsNotEmpty(name)) { */
    AND Name LIKE /*@ name */'A%' ESCAPE '\'
/*% } */
/*% if (kinds.Length > 0) { */
    AND Kind IN /*@ kinds */('A')
/*% } */
ORDER BY
/*% if (desc) { */
    /*# order */Id DESC
/*% } else { */
    /*# order */Id
/*% } */
LIMIT
    /*@ limit */10
OFFSET
    /*@ offset */0
