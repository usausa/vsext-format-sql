insert into Users (Id, Name)
values (1, 'A'), (2, 'B');
insert into Users (Id, Name)
values (1, 'A');
insert into Users (Id, Name)
select Id, Name from Members;
