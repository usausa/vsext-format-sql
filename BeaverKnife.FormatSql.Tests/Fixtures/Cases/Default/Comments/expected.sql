-- ユーザー
SELECT
    Id, -- 番号
    -- 名前
    Name,
    /* 区分 */ Kind
FROM Users -- 表
-- 条件
WHERE
    Id = 1 -- 主キー
    /* 削除 */
    AND Deleted = 0
    /* 状態 */ AND Status = 1 /* 有効 */
