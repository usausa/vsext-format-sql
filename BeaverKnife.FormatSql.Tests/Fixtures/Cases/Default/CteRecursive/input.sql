with recursive
  t (Id, ParentId, Depth) as (
    select
      Id
      , ParentId
      , 1
    from
      Groups
    where
      ParentId is null
    union all
    select
      g.Id
      , g.ParentId
      , t.Depth + 1
    from
      Groups g
    inner join
      t on t.Id = g.ParentId
  )
select
  Id
from
  t
order by
  Depth
