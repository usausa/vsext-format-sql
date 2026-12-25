select o.Id
from Orders o
inner join OrderDetails d on d.OrderId = o.Id
left join ShippingAddresses a on a.OrderId = o.Id and a.Deleted = 0
left join LATERAL generate_series(o.FirstDetailNumber, o.LastDetailNumber) as n on true
inner join CustomerInvoiceAddresses c on c.CustomerInvoiceId = o.CustomerInvoiceId
inner join CustomerInvoiceAddresses e using (CustomerInvoiceId, CustomerInvoiceNumber, Kind);
