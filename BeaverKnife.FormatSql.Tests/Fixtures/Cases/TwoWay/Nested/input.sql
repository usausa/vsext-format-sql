SELECT Id FROM Users WHERE Id IN (
    SELECT UserId FROM Members
    /*% if (groupId is not null) { */
    WHERE GroupId = /*@ groupId */1
        /*% if (active) { */
        AND Deleted = 0
        /*% } */
    /*% } */
)
