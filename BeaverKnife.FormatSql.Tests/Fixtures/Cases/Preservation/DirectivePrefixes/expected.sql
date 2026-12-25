UPDATE Users
SET
/*IF a*/
    , Name = /*name*/'A'
    /*ELSE*/, Name = 'B'
/*END*/
    /*IF b*/, Kind = /*kind*/1
    /*ELSE*/, Kind = 2/*END*/
/*BEGIN*/
WHERE
/*IF c*/
    Status = 1
/*END*/
/*FOR names*/
/*FIRST*/
    AND (
/*END*/
        /*NEXT 'OR '*/Name = /*#current*/'A'
/*LAST*/
    )
/*END*/
/*END*/
/*END*/
