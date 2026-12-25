select
  /*%expand*/*
from
  Users
where
/*%if name != null */
  Name = /* name */'A'
/*%end*/
/*%if kind != null */
  and Kind = /* kind */'A'
/*%end*/
order by
  Id
