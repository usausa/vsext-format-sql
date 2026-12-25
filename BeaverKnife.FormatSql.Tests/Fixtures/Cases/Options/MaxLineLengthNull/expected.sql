SELECT u.Id, u.Name FROM Users u LEFT JOIN Orders o ON o.UserId = u.Id WHERE u.Deleted = 0 AND u.Id IN (SELECT UserId FROM Members WHERE GroupId = 10);
SELECT u.Id
FROM Users u
LEFT JOIN ShippingAddresses a ON a.UserId = u.Id
WHERE
    u.Kind IN ('A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R')
    AND (u.CreatedAt >= '2026-01-01' OR u.UpdatedAt >= '2026-01-01' OR u.Remarks IS NOT NULL OR u.Status = 1)
