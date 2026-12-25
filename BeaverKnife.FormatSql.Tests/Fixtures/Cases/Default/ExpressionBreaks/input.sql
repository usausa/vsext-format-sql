select
    Price * 2
        + Rank as Total, Name
    as UserName,
    Id
from
    Users
where Price * 2
  + Rank > 10
    and Status
    = 1
