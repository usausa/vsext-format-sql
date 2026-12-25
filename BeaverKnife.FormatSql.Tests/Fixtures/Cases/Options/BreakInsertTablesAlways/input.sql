insert into Users (Id, Name) values (1, 'A')
on conflict (Id) do nothing;
insert into Users (Id, Name) values (1, 'A'), (2, 'B');
insert into Users (Id, Name)
select Id, Name from Members;
insert into Users
default values;
merge into Users u using Members m on u.Id = m.Id
when not matched then insert (Id)
values (m.Id);
values (1, 'A')
order by 1
