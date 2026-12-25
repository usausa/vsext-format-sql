SELECT Id
FROM
    (
        SELECT Id
        FROM Users
    ) u
WHERE
    Id IN
        (
            SELECT UserId
            FROM Members
        )
    AND Kind = (
        SELECT MAX(Kind)
        FROM Kinds
    )
