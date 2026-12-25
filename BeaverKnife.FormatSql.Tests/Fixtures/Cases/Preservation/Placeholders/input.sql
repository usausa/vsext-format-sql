select Id, %(from)s as Name, Rank % 10
from Users
where Id=%s and Name like %(select)s and Kind in (%s,%s)
order by Id
limit %s offset %(offset)s;
insert into Users (Id, Name) values (%s, %(name)s);
insert into Users (Id, Name) values %s
