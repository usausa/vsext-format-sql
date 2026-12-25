-- 一覧
SELECT -- 列
    Id /* 番号 */,
    /* 名前 */ Name -- 表示名
    , Kind
    -- 区分の後
FROM Users /* 表 */
-- 条件の前
WHERE -- 条件
    Status = 1 /* 有効 */
    AND /* 削除 */ Deleted = 0
/* 並び */ ORDER BY Id
    -- 文の終わり
;
-- 次の文
SELECT 1 -- 数
