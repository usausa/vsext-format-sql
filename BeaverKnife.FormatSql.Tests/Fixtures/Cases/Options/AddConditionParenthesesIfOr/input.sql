select Id, case when Kind = 1 and Deleted = 0 then 'A' when Kind = 2 or Kind = 3 then 'B' end as Label
from Users
inner join Groups on Groups.Id = Users.GroupId and Groups.Deleted = 0
where IsActive = 1 and (Value1 > 0 or Value2 > 0) and Age between 20 and 30
