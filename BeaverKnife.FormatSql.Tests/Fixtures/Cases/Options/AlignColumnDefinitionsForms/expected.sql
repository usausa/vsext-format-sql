CREATE TABLE Orders (
    -- number
    Id        bigint IDENTITY(1, 1)                NOT NULL, -- first
    Name      nvarchar(50) COLLATE Japanese_CI_AS  NOT NULL  DEFAULT N'',
    Total     AS (Price * Quantity) PERSISTED, /* computed */
    Price     decimal(10, 2)                       NOT NULL
        DEFAULT 0,
    Quantity  int /* pieces */                     NOT NULL  DEFAULT 1 CHECK (Quantity > 0),
    Note      nvarchar(max),
    番号      int                                  NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (Id),
    UNIQUE (Name, Price)
);
CREATE TABLE Small (Id int NOT NULL, Name text NULL);
