CREATE TABLE t (
    Id int NOT NULL,
    Name varchar(50) NOT NULL,
    Kind int NOT NULL,
    Price decimal(10, 2)
);
CREATE TABLE u (
    Id bigint GENERATED ALWAYS AS IDENTITY (START WITH 1000000000 INCREMENT BY 1000000000 CACHE 100) NOT NULL,
    Kind int NOT NULL CHECK (
        Kind IN (1, 2, 3)
        AND (Price IS NULL OR Price BETWEEN 10000 AND 20000)
    ),
    Price decimal(10, 2) DEFAULT (
        SELECT max(Price)
        FROM Prices
        WHERE
            Kind = 1
            AND Status = 2
            AND Deleted = 0
    ),
    FOREIGN KEY (
        FirstReferenceNumber,
        SecondReferenceNumber
    ) REFERENCES Others (FirstNumber, SecondNumber)
);
CREATE TABLE events_first PARTITION OF events
    FOR VALUES FROM ('2026-01-01 00:00:00') TO ('2026-02-01 00:00:00');
CREATE VIEW LongList (
    FirstColumnName,
    SecondColumnName,
    ThirdColumnName,
    FourthColumnName
) AS
SELECT
    1,
    2,
    3,
    4;
