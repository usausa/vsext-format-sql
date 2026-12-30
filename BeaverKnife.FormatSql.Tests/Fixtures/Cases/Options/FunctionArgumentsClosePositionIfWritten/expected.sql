SELECT
    COALESCE(
        Name,
        'A') AS Name,
    GREATEST(
        Rank,
        Price
    ) AS Score
FROM Users;
