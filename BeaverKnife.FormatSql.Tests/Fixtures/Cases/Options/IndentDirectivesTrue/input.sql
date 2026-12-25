select
  Id
from
  Users
where
  Id in (
    select
      UserId
    from
      Members
    where
      Deleted = 0
/*% if (groupId is not null) { */
      and GroupId = /*@ groupId */1
/*% } */
  )
