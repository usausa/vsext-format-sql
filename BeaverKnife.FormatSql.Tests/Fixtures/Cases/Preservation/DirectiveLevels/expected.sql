SELECT
    Id
    /*% if (a) { */
    , Name
    /*% } */
FROM Users
/*% if (b) { */
WHERE
    Kind = 1
    /*% if (c) { */
    AND Status = 1
    /*% } else { */
    AND Status = 2
    /*% } */
    AND Id IN (
        SELECT UserId
        FROM Members
        /*% if (d) { */
        WHERE Deleted = 0
        /*% } */
    )
/*% } */
ORDER BY Id
