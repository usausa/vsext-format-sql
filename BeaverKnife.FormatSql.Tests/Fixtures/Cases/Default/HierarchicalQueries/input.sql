select Id, Name from Members start with ParentId is null connect by prior Id = ParentId;
select m.Id, m.Name, level
from Members m join Groups g on g.Id = m.GroupId
where m.Status = 1 and g.Kind = 2
start with m.ParentId is null and m.Rank = 1
connect by nocycle prior m.Id = m.ParentId and level <= 5
order siblings by m.Name, m.Id;
select Name from Members
connect by prior Id = ParentId start with Id = @Id
order by level;
select lpad(' ', level) || Name, connect_by_root Name, sys_connect_by_path(Name, '/') from Members start with Id in (select RootId from Roots) connect by prior Id = ParentId;
select Start, Connect from Start where Connect = 1 order by Start;
