/*!using System.Linq */
/*%
    var any = ids.Any();
*/
SELECT *
FROM Users
/*% if (any) { */ -- 指定あり
WHERE Id IN /*@ ids */(1, 2)
/*% } */
;
