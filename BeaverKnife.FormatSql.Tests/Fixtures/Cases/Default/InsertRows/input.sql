insert into
  Users (Id, Name)
values
  (1, 'A')
  , (2, 'B')
on conflict (Id) do update set
  Name = EXCLUDED.Name
