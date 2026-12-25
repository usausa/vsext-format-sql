-- 更新
merge into Users u -- 表
using Members m -- 元
on u.Id = m.Id -- 条件
-- あるとき
when matched -- 一致
and m.Deleted = 0 -- 有効
then -- 更新
    -- 名前
    update set Name = m.Name -- 名前
    -- 更新の後
        -- 本体の後
-- ないとき
when not matched then /* 追加 */
    insert (Id) -- 列
    values (m.Id) /* 値 */
-- 記録
output $action -- 種類
; -- 終わり
