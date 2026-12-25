(
  select
    Id
  from
    Users
  order by
    Id
  limit
    10
)
union all
(
  select
    Id
  from
    Members
  order by
    Id
  limit
    10
)
order by
  Id
