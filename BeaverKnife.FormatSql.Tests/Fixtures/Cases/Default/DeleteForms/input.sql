delete from Users
using Members m, Orders o where m.UserId = Users.Id and o.UserId = Users.Id returning Users.Id;
delete top (10) from Users
output deleted.Id into @Ids where Status = 0;
delete Users
where Status = 0
