;with a as (select Id from Users)
select Id from a;
with a as (select Id from Users where Kind = 1) update Users set Deleted = 1 where Id in (select Id from a);
with a (Id, Name) as materialized (select Id, Name from Users), b as not materialized (values (1), (2)) delete from Users using a where a.Id = Users.Id;
with moved as (delete from Users where Deleted = 1 returning Id, Name) insert into Logs (Id, Name) select Id, Name from moved;
with recursive t as (select Id from Groups where ParentId is null union all select g.Id from Groups g inner join t on t.Id = g.ParentId) search depth first by Id, ParentId set Ordering cycle Id set IsCycle using Path select Id from t order by Ordering;
select Id from (with a as (select Id from Users) select Id from a) x
where x.Id = 1;
with a as (with b as (select Id from Users) select Id from b) select Id from a;
with xmlnamespaces ('urn:a' as a, default 'urn:b'), u as (select Id from Users) select Id from u for xml path('user')
