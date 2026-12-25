SELECT
    COALESCE( -- 名前
        Name, -- 漢字
        /* かな */ Kana
        -- 既定
        , '-'
    ),
    (
        -- 件数
        SELECT COUNT(*) -- すべて
        FROM Orders
        -- 終わり
    ) AS Orders
FROM Users
WHERE
    Kind IN (1, /* 2 */ 3) /* 種類 */
    AND (
        Status = 1 -- 有効
        -- 停止
        OR Status = 2
    )
    AND Id NOT IN /* 会員 */ (
        SELECT UserId
        FROM Members /* 全員 */
    )
