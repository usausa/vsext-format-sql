select Id from Users
where Kind = 1
/*% if (a) { */
and Status = 1
  -- 有効だけ
/*% } */
select Name from Members where Deleted = 0 /*% if (b) { */
and GroupId = 1
/*% } */ /* 次 */ update Users set Deleted = 1
/*% if (c) { */
where Kind = 2
/*% } else { */
where Kind = 3
/*% } */
delete from Members where Kind = 1 /*% if (d) { */
delete from Users where Kind = 1 and
Deleted = 1
/*% } */
exec  Cleanup
