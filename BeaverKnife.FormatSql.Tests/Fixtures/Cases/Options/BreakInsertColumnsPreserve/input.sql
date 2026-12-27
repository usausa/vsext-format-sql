insert into
Users
(Id, Name)
values
(1, 'A');
insert into Users
(Id, Name)
values (1, 'A');
insert into Users (Id, Name) values
(1, 'A');
insert into
Users (Id, Name)
values (1, 'A');
merge into Users u
using Members m on u.Id = m.Id when not matched then insert
(Id)
values (m.Id)
