select coalesce(
Name,
'A'
) as Name, Id from Users where Kind in (
1,
2
);
