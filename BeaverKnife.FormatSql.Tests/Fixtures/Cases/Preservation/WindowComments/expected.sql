SELECT SUM(Price) OVER ( -- 合計
    PARTITION BY UserId, -- 利用者
        Kind
    -- 順
    ORDER BY CreatedAt
    -- 終わり
) AS Total
FROM Orders
WINDOW w AS (/* 並び */ ORDER BY Id)
