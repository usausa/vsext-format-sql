update
  Users
set
  Rank = case
    when Status = 1 then 10
    when Status = 2 then 20
    else 0
  end
where
  Id in (
    select
      UserId
    from
      Members
    where
      GroupId = 10
  )
