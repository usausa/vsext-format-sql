select
  Id
  , ROW_NUMBER() over (partition by UserId order by CreatedAt desc) as No
  , SUM(Price) over (partition by UserId order by CreatedAt rows between unbounded preceding and current row) as Total
from
  Orders
