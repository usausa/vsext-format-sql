SELECT
    - -1,
    Rank - -1,
    @Rank :=1,
    Data->>'a',
    Data @>'{}',
    Name =~'a',
    Name~*'a',
    Ids&&@Ids,
    Total+=1
FROM Users
WHERE
    Rank <@Rank
    AND Id = @Id
    AND Name = $1
