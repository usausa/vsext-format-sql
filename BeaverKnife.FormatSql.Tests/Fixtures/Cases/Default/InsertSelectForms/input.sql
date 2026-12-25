insert into Logs (Id, Name) select Id, Name from Users where Kind = 1;
insert into Logs
(Id, Name)
select Id, Name
from Users;
insert into Logs (Id) (select Id
from Users);
insert into Logs (Id) select Id from Users union all select Id from Members
order by Id;
insert /*+ append */ into Logs (Id)
select /*+ parallel(4) */ Id
from Users;
insert into Logs (Id) with a as (select Id from Users where Kind = 1) select Id
from a;
insert into Logs (Id) output inserted.Id select Id
from Users;
insert into Logs
select top (10) Id, Name from Users
