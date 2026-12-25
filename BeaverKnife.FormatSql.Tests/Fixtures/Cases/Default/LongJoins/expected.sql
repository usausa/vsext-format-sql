SELECT o.Id
FROM Orders o
INNER JOIN OrderDetails d ON d.OrderId = o.Id
LEFT JOIN ShippingAddresses a
    ON a.OrderId = o.Id
    AND a.Deleted = 0
LEFT JOIN LATERAL generate_series(o.FirstDetailNumber, o.LastDetailNumber) AS n
    ON true
INNER JOIN CustomerInvoiceAddresses c
    ON c.CustomerInvoiceId = o.CustomerInvoiceId
INNER JOIN CustomerInvoiceAddresses e
    USING (CustomerInvoiceId, CustomerInvoiceNumber, Kind);
