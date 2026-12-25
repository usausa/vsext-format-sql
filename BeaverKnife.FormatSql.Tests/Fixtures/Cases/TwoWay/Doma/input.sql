select /*%expand*/* from Users where
/*%if name != null */
Name = /* name */'A'
/*%elseif kind != null */
Kind = /*^ kind */'A'
/*%else*/
Status = 1
/*%end*/
/*%for id : ids */
and Id <> /* id */1
/*%end*/
/*# orderBy */
