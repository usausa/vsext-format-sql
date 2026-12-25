select u.Id, u.Name as UserName, "Kind", [Rank], Count(*) Total, dateadd(day, 1, Created), true
from dbo.Users u with (nolock)
join #Temp t on t.[Key] = u.Id and t.Key = @Id
where Data.exist('/a') = 1 and Kind = /*@ kind */Kind and /*# order */Id = :user.Name
order by UserName;
insert into Users (Id, Name) values (1, Name);
create table Orders (Id int, constraint PK_Orders primary key (Id));
