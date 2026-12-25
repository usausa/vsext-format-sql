with
a as (select Id from Users), b as (select Id from Members)
select Id from a;
with a as (select Id from Users),
b as (select Id from Members) select Id from a;
insert into Logs (Id) with
a as (select Id from Users) select Id from a
