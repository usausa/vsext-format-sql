select /*@ id */1 , /* id */ 2, /*@ ids */(1, 2)
from Users
where Id=/*@ id */1 and Name = /*@ name */'A  B' and Kind in/*@ kinds */('A','B')
    and Rank > /*@ rank */10 ;
delete from Users
where Id = /*@ id */1;
