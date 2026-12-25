values (1, 'a');
values (1, 'a'), (2, 'b');
values
(1, 'a')
order by 1;
select * from (values (1, 'a'), (2, 'b')) as v (Id, Name);
select v.Id
from (values (1, 'a')) as v (Id, Name)
inner join Users u on u.Id = v.Id;
select Id from Users union all
values (1), (2);
select Id from Users where Id in (values (1), (2)) order by Id limit 10
