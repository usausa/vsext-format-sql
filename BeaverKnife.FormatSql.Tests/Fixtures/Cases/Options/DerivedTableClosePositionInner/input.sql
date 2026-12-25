select
  u.Id
from
  Users u
inner join (
  select
    UserId
    , SUM(Price) as Total
  from
    Orders
  group by
    UserId
) o on o.UserId = u.Id
