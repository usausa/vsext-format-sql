select
  Id
  , Name
from
  Users
where
  Deleted = 0
/*% if (name is not null) { */
  and Name = /*@ name */'abc'
/*% } */
order by
  /*# order */Id
limit
  /*@ limit */10
offset
  /*@ offset */0
