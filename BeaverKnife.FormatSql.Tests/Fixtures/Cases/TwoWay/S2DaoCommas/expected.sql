UPDATE Users
SET
/*IF name != null*/
    Name = /*name*/'A'
/*END*/
    /*IF kind != null*/, Kind = /*kind*/'A'/*END*/
WHERE Id = /*id*/1
