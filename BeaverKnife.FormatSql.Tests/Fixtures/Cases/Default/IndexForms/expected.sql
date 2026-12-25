CREATE INDEX IX_Users_Name ON Users(Name);
CREATE UNIQUE INDEX IF NOT EXISTS UX_Users_Code
    ON Users (Code)
    WHERE Deleted = 0;
CREATE NONCLUSTERED INDEX IX_Orders_CreatedAt
    ON dbo.Orders(CreatedAt DESC, Id ASC)
    INCLUDE (CustomerId, Price)
    WHERE Price IS NOT NULL
    WITH (online = ON, fillfactor = 90) ON [PRIMARY];
CREATE INDEX CONCURRENTLY ix_items_name
    ON ONLY items USING btree(
        lower(name) COLLATE "C",
        kind DESC NULLS LAST
    ) TABLESPACE fast;
CREATE INDEX IX_Orders_Customer
    ON dbo.Orders (CustomerId, CreatedAt)
    WHERE Status BETWEEN 1 AND 5;
CREATE INDEX IX_Orders_All
    ON dbo.Orders (CustomerId, CreatedAt, Status, Price, Quantity, Total);
CREATE CLUSTERED COLUMNSTORE INDEX CCI_Sales ON dbo.Sales;
CREATE FULLTEXT INDEX
    ON dbo.Items(Name language 1041) KEY INDEX PK_Items
    ON Catalog;
