select Id from Users
order by Id
limit 10
offset 20;
select Id from Users order by Id
limit
    20, 10;
select Id from Users order by Id
offset 20 rows fetch next 10 rows only;
select Id from Users
order by Id fetch first 10 rows with ties
