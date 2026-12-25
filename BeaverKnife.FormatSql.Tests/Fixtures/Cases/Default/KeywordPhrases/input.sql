select Id, Price mod 10 as Rest, Price div 2, Created at time zone 'Asia/Tokyo', overlay(Name placing '*' from 2 for 3), trim(both '-' from Name), count(all Kind), Price Mod, Mod(Price, 10), Any
from Users
where Id = any (@Ids) and Price > all (select Price from Orders) and Name like some (@Names) and Name sounds like 'smith' and (Started, Ended) overlaps (@Start, @End) and match (Name, Memo) against ('sql' in boolean mode) and Price between symmetric 10 and 1
group by rollup (Kind, Rank), grouping sets ((Kind), cube (Rank, Status), ());
select Kind, count(*) from Users group by Kind with rollup;
select p.Name, p.[2025], p.[2026] from (select Name, Year, Price from Orders) o pivot (sum(Price) for Year in ([2025], [2026])) as p;
select * from Orders tablesample bernoulli (10) repeatable (1) cross join unnest(@Ids) with ordinality as i (Id, Rank);
select u.Id, u.Name from Users for system_time as of @Date u join Orders for system_time from @Start to @End o on o.UserId = u.Id;
select first_value(Price) ignore nulls over (partition by Kind order by Id rows between unbounded preceding and current row exclude ties) from Orders;
select Id, Name from Members start with ParentId is null connect by nocycle prior Id = ParentId order siblings by Name;
select Id from Users u join Orders Pivot on u.Id = Pivot.Id option (hash group, loop join, optimize for (@Id unknown), recompile);
select Id, Name from Users for xml path('User'), root('Users'), type, elements xsinil;
select Id from Users where Id = 1 lock in share mode;
insert into Users (Id, Name) overriding system value values (1, 'A');
delete from Users where current of UserCursor
