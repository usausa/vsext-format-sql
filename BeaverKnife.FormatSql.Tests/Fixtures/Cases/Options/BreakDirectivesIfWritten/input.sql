select
  *
from
  Users
where
  1 = 1 /*% if (name is not null) { */ and
  Name = /*@ name */'A' /*% } */ /*% if (kind is not null) { */ and
  Kind = /*@ kind */'A' /*% } */
order by
  Id
