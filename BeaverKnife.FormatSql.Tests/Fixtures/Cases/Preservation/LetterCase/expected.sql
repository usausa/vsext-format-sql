/*!using System.Text */
SELECT
    users.id,
    [Users].[Name],
    data.value('(/A)[1]', 'INT'),
    geography::Point(1, 2, 4326),
    @Id,
    :user.Address.City,
    N'Text',
    shape.STArea()
FROM users
WHERE
    name = /*@ Name */'ABC'
    AND kind = /*@ Kind */NULL
    AND total = /*@ Total */Total
/*% if (Name.Length > Limit(1)) { */
    AND length(name) > limit
/*% } */
ORDER BY /*# Order */Id;
-- @formatter:off
SELECT COUNT(*) FROM Users;
-- @formatter:on
EXEC dbo.GetUsers @Id = 1;
SELECT count(*) FROM users
