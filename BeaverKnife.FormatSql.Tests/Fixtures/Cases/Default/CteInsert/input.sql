insert into
  Logs (Id)
with
  a as (
    select
      Id
    from
      Users
    where
      Status = 1
  )
select
  Id
from
  a
