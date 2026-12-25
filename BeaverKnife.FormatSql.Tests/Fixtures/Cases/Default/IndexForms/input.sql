create index IX_Users_Name on Users(Name);
create unique index if not exists UX_Users_Code on Users (Code) where Deleted = 0;
create nonclustered index IX_Orders_CreatedAt
on dbo.Orders(CreatedAt desc, Id asc)
include(CustomerId, Price)
where Price is not null
with(online=on, fillfactor=90) on [PRIMARY];
create index concurrently ix_items_name on only items using btree(lower(name) collate "C", kind desc nulls last) tablespace fast;
create index IX_Orders_Customer on dbo.Orders (CustomerId, CreatedAt) where Status between 1 and 5;
create index IX_Orders_All on dbo.Orders (CustomerId, CreatedAt, Status, Price, Quantity, Total);
create clustered columnstore index CCI_Sales on dbo.Sales;
create fulltext index on dbo.Items(Name language 1041) key index PK_Items on Catalog;
