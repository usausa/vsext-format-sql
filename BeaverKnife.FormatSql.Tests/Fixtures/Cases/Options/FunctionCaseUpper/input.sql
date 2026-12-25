select Id, Count(*) as Count, Left(Name, 10) Left, dbo.GetName(Id), Data.value('(/a)[1]', 'int'), convert(varchar(10), GetDate(), 112),
    case when Row_Number() over (partition by Kind order by Id) = 1 then Current_Timestamp end
from Users u (nolock)
cross apply String_Split(u.Tags, ',') Tags
join Orders as Orders (Id, Name) on Coalesce(u.Id, 0) = Orders.Id
where Lower(Name) = /*@ name */'a' and Created > SysDate - interval Days(Id) day
having Sum(Price) > 0;
insert into Logs (Id, Date) values (NewId(), Date('2026-01-01'));
create table Items (Id int default Next(1), Created timestamp default current_timestamp, check (Length(Name) > 0));
create index IX_Items on Items (Lower(Name), Name(10));
