SELECT Id FROM Users
    /*% if (all) { */
    WHERE Status = 1
    /*% } else { */
    WHERE Status = 1 AND Deleted = 0
    /*% } */
ORDER BY Id
