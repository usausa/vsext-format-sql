select Id ,Name,sum( Price ) as Total,count ( * ),Rank+1,Rank  +  1,Rank*-1,coalesce(Kind,'A')||'B'
from Users
where Id=1 and Rank>=10 and Price<>-1 and Kind in('A','B') and(Status=1) and Name like'A%' ;
