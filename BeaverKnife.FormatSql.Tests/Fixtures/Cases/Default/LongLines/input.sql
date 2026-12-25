select coalesce(u.DisplayName, u.FirstName, u.LastName, u.EMailAddress, 'unknown') as DisplayName, u.Id
from Users u
where (u.Status = 1 or u.Status = 2) and (u.CreatedAt >= '2026-01-01' or u.UpdatedAt >= '2026-01-01' or u.Remarks is not null)
order by u.Id;

select
    case when o.Status = 1 and o.ShippedAt is null and o.CreatedAt < '2026-01-01' then 'delayed' when o.Status = 2 then 'shipped' end as State,
    o.Price * (1 + o.TaxRate) - coalesce(o.Discount, 0) - coalesce(o.Campaign, 0) - coalesce(o.Coupon, 0) as Total
from Orders o;

select u.Id, u.Name from Users u where u.Id in (select UserId from Members where GroupId = 10);

update Users set Name = 'administrator', UpdatedAt = CURRENT_TIMESTAMP where Id = 1;
delete from UserLoginHistories where LoginAt < '2025-01-01' and Succeeded = 1 -- old rows
