select
    count(*),
    dbo.GETNAME(Id),
    cast(Price as INT),
    coalesce(max(Price), 0) as MAX,
    current_timestamp
from generate_series(1, 10) as Numbers (Value)
where exists (
    select top 1 abs(Id)
    from Users
    where year(Created) = 2026
)
group by rollup (Kind)
