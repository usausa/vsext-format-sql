select
    Id,
    Name as UserName,
    LEFT(Kind, 1),
    null,
    TRUE
from Users
where
    Status is not null
    and Kind in ('A', 'B')
order by Rank desc nulls last
limit 10;
DROP TABLE Users
