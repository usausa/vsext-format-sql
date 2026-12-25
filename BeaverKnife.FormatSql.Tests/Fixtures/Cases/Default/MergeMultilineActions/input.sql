merge into
  Users u
using
  Members s
  on u.Id = s.Id and
  u.Kind = s.Kind
when matched and s.UpdatedAt > u.UpdatedAt and s.Status = 1 and u.Deleted = 0 and u.Kind = s.Kind then
  update
  set
    Name = s.Name
    , Rank = s.Rank
when not matched then
  insert (Id, Name, Kind)
  values
    (s.Id, s.Name, s.Kind)
when not matched by source then
  delete
output
  $action
  , inserted.Id
into @log;
