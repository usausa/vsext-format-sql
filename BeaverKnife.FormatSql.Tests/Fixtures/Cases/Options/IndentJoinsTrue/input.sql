select
  u.Id
  , u.Name
from
  Users u
inner join
  Members m on m.UserId = u.Id
where
  u.Status = 1 and
  m.Deleted = 0
