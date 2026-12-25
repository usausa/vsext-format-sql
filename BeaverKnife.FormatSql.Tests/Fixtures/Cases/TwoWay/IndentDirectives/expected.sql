SELECT Id
FROM Users
WHERE Id IN (
    SELECT UserId
    FROM Members
    WHERE
        Deleted = 0
        /*% if (groupId is not null) { */
        AND GroupId = /*@ groupId */1
        /*% } */
)
