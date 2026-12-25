insert into Users values (1, 'A');
insert into Users (Id, Name) values (1, 'A'), (2, 'B');
insert into Users(Id, Name) values
(1, 'A');
insert into Users
default values;
insert or replace into Users (Id, Name)
values (1, 'A');
insert ignore into Users (Id)
values (1);
insert top (10) into Users with (tablock) (Id, Name) output inserted.Id, inserted.Name into #Ids (Id, Name)
values (1, 'A');
insert into Users as u (Id, Name)
values (1, 'A') on conflict (Id) where Deleted = 0 do update set Name = excluded.Name, UpdatedAt = now() where u.Kind = 1 returning u.Id, u.Name;
insert into Users (Id, Name)
values (1, 'A')
on duplicate key update Name = values(Name), Rank = Rank + 1;
insert into Users (Id) values (1) on conflict do nothing;
insert into Users set Id = 1, Name = 'A';
insert into Logs (Id)
exec GetIds @kind = 1;
