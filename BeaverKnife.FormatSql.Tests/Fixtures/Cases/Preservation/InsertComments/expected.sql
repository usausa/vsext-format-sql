-- 追加
INSERT INTO Users -- 表
    ( -- 列
        Id, -- 番号
        /* 名前 */ Name
        -- 最後
    ) -- 列の後
VALUES -- 値
    (
        /*@ id */1, -- 番号
        'A' /* 名前 */
    )
-- 衝突
ON CONFLICT (Id) DO NOTHING; -- 終わり
INSERT INTO Users (Id, Name)
VALUES
    -- 1 件目
    (1, 'A'), -- A
    /* 2 件目 */ (2, 'B')
-- 後ろ
;
INSERT INTO
    -- 表
    Users (Id) -- 列
-- 元
SELECT Id
FROM Members
