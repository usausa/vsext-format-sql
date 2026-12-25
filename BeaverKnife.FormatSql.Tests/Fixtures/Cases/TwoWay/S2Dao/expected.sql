SELECT *
FROM Users
/*BEGIN*/
WHERE
/*IF name != null*/
    Name = /*name*/'A'
/*END*/
/*IF kind != null*/
    AND Kind = /*kind*/'A'
-- ELSE AND Kind IS NULL
/*END*/
/*END*/
ORDER BY /*$order*/Id
