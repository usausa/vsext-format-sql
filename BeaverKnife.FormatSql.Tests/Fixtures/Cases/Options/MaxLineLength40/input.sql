select u.Id, u.Name from Users u;
select u.Id from Users u where u.Id = 10;
select u.Id
from Users u
left join Orders o on o.UserId = u.Id
where u.Kind in ('A', 'B', 'C', 'D', 'E', 'F')
and (u.Status = 1 or u.Rank > 10)
and (u.Status = 2 or u.Rank > 20 or u.Remarks is null)
