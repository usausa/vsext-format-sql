select cast(Price as decimal(10, 2)), convert(varchar(max), Name), convert(Name, char), Created::timestamp with time zone, geography::Point(1, 2, 4326), Date
from Orders
where Created >= date '2026-01-01' and Updated < now() - interval '7 days';
create table Orders (
    Id int not null,
    Name nvarchar(50) collate Japanese_CI_AS null,
    Price double precision default cast(0 as double precision),
    Date date,
    Kind dbo.KindType,
    Total as (Price * 2),
    primary key (Id)
);
