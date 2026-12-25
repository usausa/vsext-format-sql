create or alter view dbo.ActiveUsers with schemabinding as
select u.Id, u.Name
from dbo.Users u
where u.Status = 1
with check option;
go
create or replace view recent_orders(id, name) as with recent as (select id, user_id from orders where created_at > '2026-01-01')
select r.id, u.name from recent r join users u on u.id = r.user_id;

create materialized view if not exists totals
as
    select user_id, sum(price) as total
    from orders group by user_id
with no data;

create view numbers as
values (1, 'one'), (2, 'two');

create view everyone as
(select id from users)
union all
select id from guests;

create view names as select name from users;
create temporary table copies as
select * from users where status = 1;
