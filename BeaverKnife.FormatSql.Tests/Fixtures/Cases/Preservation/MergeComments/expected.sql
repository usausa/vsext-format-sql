-- 更新
MERGE INTO Users u -- 表
USING Members m -- 元
    ON u.Id = m.Id -- 条件
-- あるとき
WHEN MATCHED -- 一致
    AND m.Deleted = 0 -- 有効
THEN -- 更新
    -- 名前
    UPDATE SET Name = m.Name -- 名前
    -- 更新の後
        -- 本体の後
-- ないとき
WHEN NOT MATCHED THEN /* 追加 */
    INSERT (Id) -- 列
    VALUES (m.Id) /* 値 */
-- 記録
OUTPUT $action -- 種類
; -- 終わり
