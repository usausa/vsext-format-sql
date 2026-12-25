SELECT
    cast(Price AS DECIMAL(10, 2)),
    convert(VARCHAR(MAX), Name),
    convert(Name, CHAR),
    Created::TIMESTAMP WITH TIME ZONE,
    geography::Point(1, 2, 4326),
    Date
FROM Orders
WHERE
    Created >= DATE '2026-01-01'
    AND Updated < now() - INTERVAL '7 days';
CREATE TABLE Orders (
    Id INT NOT NULL,
    Name NVARCHAR(50) COLLATE Japanese_CI_AS NULL,
    Price DOUBLE PRECISION DEFAULT cast(0 AS DOUBLE PRECISION),
    Date DATE,
    Kind dbo.KindType,
    Total AS (Price * 2),
    PRIMARY KEY (Id)
);
