SELECT
    Id,
    /*% if (a) { */ Name,
    /*% } else { */ Kana AS Name, /*% } */
    Kind
FROM Users
/*% if (b) { */ WHERE Kind = 1 /*% } */
/*% if (c) { */
ORDER BY Id /*% } */ /* 並び */
