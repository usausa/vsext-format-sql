select u.Id, u.Name from Users u left join Orders o on o.UserId = u.Id where u.Deleted = 0 and u.Id in (select UserId from Members where GroupId = 10);
select u.Id
from Users u
left join ShippingAddresses a on a.UserId = u.Id
where u.Kind in ('A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R')
and (u.CreatedAt >= '2026-01-01' or u.UpdatedAt >= '2026-01-01' or u.Remarks is not null or u.Status = 1)
