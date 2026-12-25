SELECT Id
FROM Users
WHERE
    Kind = 1
    /*% if (a) { */
    AND Status = 1
    -- 有効だけ
    /*% } */
SELECT Name
FROM Members
WHERE
    Deleted = 0
    /*% if (b) { */
    AND GroupId = 1
    /*% } */
/* 次 */ UPDATE Users
SET Deleted = 1
/*% if (c) { */
WHERE Kind = 2
/*% } else { */
WHERE Kind = 3
/*% } */
DELETE FROM Members WHERE Kind = 1
/*% if (d) { */
DELETE FROM Users
WHERE
    Kind = 1
    AND Deleted = 1
/*% } */
exec  Cleanup
