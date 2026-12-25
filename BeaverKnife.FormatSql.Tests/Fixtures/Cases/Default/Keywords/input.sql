select Limit, u.Values, "select", Left(Name, 1) as Key, cast(Date as timestamp with time zone), null, true
from Users as u
where u.Name is not null and Kind not in ('and') or not Deleted and Rank between 1 and 10
order by Rank desc nulls first;
update Users
set Output = 1, Offset = default, Status = (Status)
where Id = any (@Ids)
