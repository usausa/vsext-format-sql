insert into Users (Id, Name, Kind, Status, CreatedAt, UpdatedAt)
values (1, 'A', 'A', 1, current_timestamp, current_timestamp);
insert into Users (Id, Name)
values (1, 'A');
select Id from Users where Status = 1 and Id in (select UserId from Members);
