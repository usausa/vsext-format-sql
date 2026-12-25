merge into
  Users u
using (
  select
    /*@ id */1 as Id
    , /*@ name */'A' as Name
) s on u.Id = s.Id
when matched then
  update set Name = s.Name
when not matched then
  insert (Id, Name) values (s.Id, s.Name);
