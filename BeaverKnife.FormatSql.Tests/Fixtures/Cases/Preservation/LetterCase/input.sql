/*!using System.Text */
SELECT Users.Id, [Users].[Name], Data.value('(/A)[1]', 'INT'), geography::Point(1, 2, 4326), @Id, :user.Address.City, N'Text', Shape.STArea()
FROM Users
WHERE Name = /*@ Name */'ABC' AND Kind = /*@ Kind */NULL AND Total = /*@ Total */Total
/*% if (Name.Length > Limit(1)) { */
    AND LENGTH(Name) > Limit
/*% } */
ORDER BY /*# Order */Id;
-- @formatter:off
SELECT COUNT(*) FROM Users;
-- @formatter:on
EXEC dbo.GetUsers @Id = 1;
SELECT COUNT(*) FROM Users
