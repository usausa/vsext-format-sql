SELECT u.Id
FROM Users u -- 利用者
    -- 会員
JOIN Members m /* 必ずある */ ON m.UserId = u.Id -- 1 件
-- 注文
LEFT JOIN -- ないこともある
    Orders o
    -- 条件
    ON o.UserId = u.Id -- 番号
    -- 削除
    AND o.Deleted = 0
JOIN Items i
    ON ( -- 明細
        i.OrderId = o.Id
        /* 種類 */ AND i.Kind = 1
        -- 終わり
    )
JOIN (
    Kinds k
    JOIN Names n -- 名前
        ON n.KindId = k.Id
) ON k.Id = i.Kind
