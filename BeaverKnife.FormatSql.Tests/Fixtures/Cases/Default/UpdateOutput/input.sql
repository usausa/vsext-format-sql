update top (10) Users
set Name = 'A', Rank += 1 output inserted.Id, deleted.Name into @Changes
where Status = 1
