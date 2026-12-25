insert into Users (Id, Name, Kind, Status, Price, Rank, CreatedAt, UpdatedAt, Remarks, Deleted) values (1, 'A', 'A', 1, 100, 1, current_timestamp, current_timestamp, '', 0);
insert into Users (Id, Name, Kind, Status, Price, Rank, CreatedAt, UpdatedAt) select Id, Name, Kind, Status, Price, Rank, CreatedAt, UpdatedAt from Members;
insert into Users (Id, Name, Kind) values (1, 'A', 1) on conflict (Id) do update set Name = excluded.Name, Kind = excluded.Kind, UpdatedAt = current_timestamp;
merge into Users u using Members m on u.Id = m.Id and u.Kind = m.Kind and u.Status = m.Status and u.Deleted = m.Deleted when matched and m.UpdatedAt > u.UpdatedAt and m.Deleted = 0 and u.Deleted = 0 then update set Name = m.Name, Kind = m.Kind, Status = m.Status, UpdatedAt = m.UpdatedAt;
with a as (select Id, Name, Kind, Status, Price, Rank from Users where Deleted = 0 and Kind = 1 and Status = 1) select Id, Name from a;
select Id, Name from Users where Deleted = 0 and Kind = 1 union all select Id, Name from Members where Deleted = 0
