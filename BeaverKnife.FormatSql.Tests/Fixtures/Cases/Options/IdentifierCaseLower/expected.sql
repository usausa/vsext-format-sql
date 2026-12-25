with active (id, name) as (
    select
        id,
        name
    from dbo.users
    where deleted = false
)
select
    a.*,
    TRIM(both ' ' from a.name)
from active a
option (recompile);
update users set name = null, status = default where id = 1;
DROP TABLE USERS
