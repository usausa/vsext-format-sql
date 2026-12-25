with
  a as (
    select
      Id
    from
      Users
    where
      Status = 1
  )
  , b (UserId, Cnt) as (
    select
      UserId
      , COUNT(*)
    from
      Orders
    group by
      UserId
  )
select
  a.Id
  , b.Cnt
from
  a
left join
  b on b.UserId = a.Id
