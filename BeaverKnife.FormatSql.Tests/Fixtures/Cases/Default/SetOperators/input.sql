select Id from Users union select Id from Members;
select Id from Users union all select Id from Members except select Id from Owners intersect select Id from Groups order by Id;
select Id from Users
minus
select Id from Members;
(select Id from Users) union all (select Id from Members) order by Id limit 10;
select u.Id from Users u where u.Id in (select Id from Members union select Id from Owners);
select Id from (select Id from Users union all select Id from Members) x;
((select Id from Users) union (select Id from Members)) except select Id from Owners;
select Id from Users union distinct
(select Id from Members order by Id limit 1)
