with
  a as (
    select
      Id
    from
      Users
  )
  , b as (
    select
      UserId
    from
      Orders
  )
select
  a.Id
from
  a
inner join
  b on b.UserId = a.Id
