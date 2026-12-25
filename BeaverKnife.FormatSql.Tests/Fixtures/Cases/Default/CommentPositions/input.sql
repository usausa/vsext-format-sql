  -- 一覧
select -- 列
    Id /* 番号 */, /* 名前 */ Name -- 表示名
    , Kind
    -- 区分の後
from Users /* 表 */
-- 条件の前
where -- 条件
    Status = 1 /* 有効 */ and /* 削除 */ Deleted = 0
/* 並び */ order by Id
    -- 文の終わり
;
    -- 次の文
select 1 -- 数
