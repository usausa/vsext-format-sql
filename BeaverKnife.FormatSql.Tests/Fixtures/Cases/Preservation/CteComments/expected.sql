-- 一覧
WITH -- 名前
-- a
a AS ( -- a の中
    SELECT Id
    FROM Users
    -- a の終わり
), -- a の後
/* b */ b (Id /* 番号 */) AS (
    SELECT Id
    FROM Members
) -- b の後
-- 本体
SELECT Id
FROM a -- 1 つ目
-- つなぐ
UNION ALL -- 全部
-- 2 つ目
SELECT Id
FROM b
-- 終わり
