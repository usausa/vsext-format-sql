select
  Id
  , Name
  , Price * 2 as Price
from
  Users
where
  Status = 1 and
  (Kind = 'A' or Kind = 'B')
order by
  Name
limit
  10
offset
  0
