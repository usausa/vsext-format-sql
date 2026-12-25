select
  Id
  , case
    when Status = 1 then 'A'
    else 'B'
  end as Kind
  , case
    when Rank > 20 then 'A'
    when Rank > 10 then 'B'
    else 'C'
  end as Grade
from (
  select
    *
  from
    Users
  where
    Status = 1
) t
where
  Id in (
    select
      UserId
    from
      Members
    where
      GroupId = 10
  )
