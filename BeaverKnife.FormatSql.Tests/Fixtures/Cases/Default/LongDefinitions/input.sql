create table t (Id int not null, Name varchar(50) not null, Kind int not null, Price decimal(10, 2));
create table u (
    Id bigint generated always as identity (start with 1000000000 increment by 1000000000 cache 100) not null,
    Kind int not null check (Kind in (1, 2, 3) and (Price is null or Price between 10000 and 20000)),
    Price decimal(10, 2) default (select max(Price) from Prices where Kind = 1 and Status = 2 and Deleted = 0),
    foreign key (FirstReferenceNumber, SecondReferenceNumber) references Others (FirstNumber, SecondNumber)
);
create table events_first partition of events for values from ('2026-01-01 00:00:00') to ('2026-02-01 00:00:00');
create view LongList (FirstColumnName, SecondColumnName, ThirdColumnName, FourthColumnName) as
select 1, 2, 3, 4;
