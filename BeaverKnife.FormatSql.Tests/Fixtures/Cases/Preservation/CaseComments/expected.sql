SELECT
    CASE -- 状態
        -- 有効
        WHEN Status = 1 -- 1
            THEN 'A' -- 有効
        WHEN Status = 2 THEN -- 2
            'B'
        /* ほか */ ELSE
            -- 不明
            'C'
        -- 終わり
    END AS Status,
    CASE Kind /* 種類 */
        WHEN 1 THEN 'X'
    END -- 種類
FROM Users
