CREATE TABLE Orders (
    Id bigint GENERATED ALWAYS AS IDENTITY,
    Tags text[],
    Data jsonb,
    Created timestamp(3) without time zone
);
SELECT TRY_CAST(Data AS varchar(100)), Id::int::text, INTERVAL FROM Orders
