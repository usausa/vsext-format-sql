/*!using System.Linq */
/*% if (all) { */
DELETE FROM Users;
/*% } else { */
DELETE FROM Users WHERE Id = /*@ id */1;
/*% } */
/*% foreach (var id in ids) { */ UPDATE Users SET Deleted = 1; /*% } */
/*% if (kind is not null) { */
SELECT Id FROM Users WHERE Kind = /*@ kind */1
/*% } */
GO
/*% var count = 0; */
