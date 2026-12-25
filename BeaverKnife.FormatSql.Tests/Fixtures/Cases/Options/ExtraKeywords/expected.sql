SELECT
    Coalesce(Deleted, FALSE) AS Deleted,
    t.false,
    "true",
    cast(Id AS INT)
FROM Users t
WHERE
    Active = TRUE
    AND Kinds = ARRAY(
        SELECT Kind
        FROM Members
    )
