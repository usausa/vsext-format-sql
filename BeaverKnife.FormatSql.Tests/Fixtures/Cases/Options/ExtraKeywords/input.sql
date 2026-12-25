select Coalesce(Deleted, false) as Deleted, t.false, "true", cast(Id as int)
from Users t
where Active = true and Kinds = array(select Kind from Members)
