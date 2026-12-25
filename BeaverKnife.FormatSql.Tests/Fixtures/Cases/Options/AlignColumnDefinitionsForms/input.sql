create table Orders (
    -- number
    Id bigint identity(1,1) not null, -- first
    Name nvarchar(50) collate Japanese_CI_AS not null default N'',
    Total as (Price * Quantity) persisted, /* computed */
    Price decimal(10,2) not null
        default 0,
    Quantity int /* pieces */ not null default 1 check (Quantity > 0),
    Note nvarchar(max),
    番号 int null,
    constraint PK_Orders primary key (Id),
    unique (Name, Price)
);
create table Small (Id int not null, Name text null);
