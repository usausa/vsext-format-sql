update Users u
set Name = m.Name
from Members m where m.UserId = u.Id and m.Deleted = 0
returning u.Id, u.Name;
update or replace Users
set (Name, Kind) = ('A', 'B')
where Id = 1
