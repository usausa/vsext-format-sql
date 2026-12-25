-- 一覧
with -- 名前
-- a
a as ( -- a の中
    select Id from Users
    -- a の終わり
), -- a の後
/* b */ b (Id /* 番号 */) as (select Id from Members) -- b の後
-- 本体
select Id from a -- 1 つ目
-- つなぐ
union all -- 全部
-- 2 つ目
select Id from b
-- 終わり
