with a as (select Id from Users where Id in (select UserId
from Members)), b as (select Id from Members) select Id from a
