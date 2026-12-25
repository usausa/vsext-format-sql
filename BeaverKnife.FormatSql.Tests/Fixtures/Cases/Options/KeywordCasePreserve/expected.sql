Select
    Id,
    Name as UserName
from Users
WHERE
    Status is Not Null
    and Kind in ('A', 'B')
