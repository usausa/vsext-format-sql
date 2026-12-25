select * from Users u with (nolock,index(IX_Users_Name)) join Orders (nolock) on Orders.UserId = u.Id left join Items i with(rowlock,holdlock) on i.OrderId = Orders.Id;
select Id from Users with (index = IX_Users_Name, forceseek (IX_Users_Name (Name)), updlock, readpast) where Id = 1 option (table hint (Users, index (IX_Users_Name), forceseek), use hint('ENABLE_PARALLEL_PLAN_PREFERENCE'), maxrecursion 10);
update u with (tablock) set Name = 'A' from Users u;
delete from Users with (tablockx, holdlock) where Id = 1;
merge into Users with (serializable) as u using Orders as o on (o.UserId = u.Id) when matched then delete;
select j.Id, j.Nolock from openjson(@Json) with (Id int '$.id', Nolock bit) j;
select coalesce(Nolock, 0) from Settings Nolock where Nolock = 1;
