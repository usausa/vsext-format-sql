SELECT
    "a  b",
    [select  1],
    `from`,
    dbo.GetName(Id),
    dbo.GetName (Id),
    Rank (),
    Prices[1:2],
    Users . Name,
    Data::text
FROM
    "Users" AS u,
    dbo . Orders
