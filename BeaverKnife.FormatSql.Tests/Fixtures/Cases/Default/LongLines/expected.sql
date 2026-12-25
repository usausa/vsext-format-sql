SELECT
    coalesce(
        u.DisplayName,
        u.FirstName,
        u.LastName,
        u.EMailAddress,
        'unknown'
    ) AS DisplayName,
    u.Id
FROM Users u
WHERE
    (u.Status = 1 OR u.Status = 2)
    AND (
        u.CreatedAt >= '2026-01-01'
        OR u.UpdatedAt >= '2026-01-01'
        OR u.Remarks IS NOT NULL
    )
ORDER BY u.Id;

SELECT
    CASE
        WHEN o.Status = 1
            AND o.ShippedAt IS NULL
            AND o.CreatedAt < '2026-01-01' THEN 'delayed'
        WHEN o.Status = 2 THEN 'shipped'
    END AS State,
    o.Price * (1 + o.TaxRate) - coalesce(
        o.Discount,
        0
    ) - coalesce(o.Campaign, 0) - coalesce(o.Coupon, 0) AS Total
FROM Orders o;

SELECT
    u.Id,
    u.Name
FROM Users u
WHERE u.Id IN (
    SELECT UserId
    FROM Members
    WHERE GroupId = 10
);

UPDATE Users
SET
    Name = 'administrator',
    UpdatedAt = CURRENT_TIMESTAMP
WHERE Id = 1;
DELETE FROM UserLoginHistories WHERE LoginAt < '2025-01-01' AND Succeeded = 1 -- old rows
