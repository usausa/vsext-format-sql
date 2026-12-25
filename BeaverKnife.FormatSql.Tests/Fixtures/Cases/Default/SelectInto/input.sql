select Id, Name
into #Users from Users
where Status = 1 option (recompile);
select Id from Users
where Id = 1 for update of Users nowait;
select Id from Users
where Id = 1
    for update skip locked;
select Id from Users
where Id = 1 lock in share mode;
