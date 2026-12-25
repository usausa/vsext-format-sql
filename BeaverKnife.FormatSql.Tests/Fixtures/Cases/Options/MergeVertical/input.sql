merge into
  Users u
using
  Members s
  on (
    u.Id = s.Id and
    u.Kind = s.Kind
  )
when matched then
  update
  set
    Name = s.Name
when not matched then
  insert (
    Id
    , Name
  ) values (
    s.Id
    , s.Name
  );
