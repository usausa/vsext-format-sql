select Kind, count(*) as Cnt,
    row_number() over w as No
from Users group by Kind, Status having count(*) > 1 and max(Rank) > 10
window w as (partition by Kind order by Rank desc)
order by Cnt desc nulls last, Kind asc
