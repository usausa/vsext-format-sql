/*!using System.Linq */
/*% if (all) { */
delete from Users;
/*% } else { */
delete from Users where Id = /*@ id */1;
/*% } */
/*% foreach (var id in ids) { */ update Users set Deleted = 1; /*% } */
/*% if (kind is not null) { */
select Id from Users where Kind = /*@ kind */1
/*% } */
GO
/*% var count = 0; */
