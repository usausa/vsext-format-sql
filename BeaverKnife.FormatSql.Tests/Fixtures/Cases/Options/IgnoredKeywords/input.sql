select Id Output, Name as UserName, cast(Id as int)
from Users
order by Id asc, Name desc
