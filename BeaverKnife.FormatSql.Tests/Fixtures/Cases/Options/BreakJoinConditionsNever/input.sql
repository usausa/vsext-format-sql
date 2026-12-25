select
  u.Id
from
  Users u
inner join
  Members m on m.UserId = u.Id
left join
  Orders o
  on o.UserId = u.Id and
  o.Deleted = 0
left join
  Items i
  on (
    i.OrderId = o.Id and
    i.Deleted = 0
  )
