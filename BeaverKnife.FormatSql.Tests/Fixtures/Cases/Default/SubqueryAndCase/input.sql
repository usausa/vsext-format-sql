select
  Id
  , case
    when Status = 1 then 'A'
    else 'B'
  end as Kind
  , COALESCE(Name, 'C') as Name
from
  Users
where
  Id in (
    select
      UserId
    from
      Members
    where
      GroupId = 10
  )
