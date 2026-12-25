select distinct Kind, Status from Users;
select
    distinct Kind,
    Status
from Users;
select top 10 Id,
    Name
from Users;
select top (10) percent with ties
    Id, Name
from Users
order by Rank;
select distinct on (Kind) Id,
    Name
from Users;
select /*+ INDEX(Users IX_Name) */ Id,
    Name
from Users;
select all Id
from Users
