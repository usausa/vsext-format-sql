-- 条件
/*% if (a) { */ -- 有効だけ
SELECT
    Id,
/*% if (b) { */
    /* 名前 */ Name,
/*% } */ -- 終わり
    Kind
FROM Users
/*% if (c) { */ -- 絞り込み
WHERE Kind = 1 /* 区分 */
/*% } */ /* 後ろ */
-- 並び
/*% if (d) { */
/*% if (e) { */
ORDER BY Id
/*% } */
/*% } */
/*% } */ -- 最後
;
