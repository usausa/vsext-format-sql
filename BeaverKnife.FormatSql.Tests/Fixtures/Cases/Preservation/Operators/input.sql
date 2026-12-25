select - -1, Rank - -1, @Rank :=1, Data->>'a', Data @>'{}', Name=~'a', Name~*'a', Ids&&@Ids, Total+=1
from Users
where Rank<@Rank and Id=@Id and Name=$1
