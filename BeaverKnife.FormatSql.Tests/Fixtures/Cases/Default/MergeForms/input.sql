merge Users as u using Members as m on u.Id = m.Id when matched then delete;
merge top (10) into dbo.Users with (holdlock) as u
using (values (1, 'A'), (2, 'B')) as s (Id, Name) on (u.Id = s.Id)
when matched and u.Name <> s.Name and u.Deleted = 0 then update set u.Name = s.Name
when not matched by target then insert (Id, Name) values (s.Id, s.Name)
when not matched by source and u.Kind = 1 then delete
output $action, inserted.Id into @log
option (recompile);
merge into Users u
using Members m
on u.Id = m.Id
when matched then do nothing
when not matched then insert default values
returning merge_action(), u.Id;
merge into Users u using Members m on (u.Id = m.Id)
when matched then update
set u.Name = m.Name, u.Rank = m.Rank
where m.Deleted = 0
delete where u.Deleted = 1
when not matched then insert (Id, Name, Kind)
values (m.Id, m.Name, m.Kind)
where m.Deleted = 0;
with s as (select Id from Members where Kind = 1) merge into Users u using s on u.Id = s.Id when matched then update set Kind = 1
