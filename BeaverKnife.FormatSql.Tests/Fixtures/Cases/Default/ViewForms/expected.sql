CREATE OR ALTER VIEW dbo.ActiveUsers WITH SCHEMABINDING AS
SELECT
    u.Id,
    u.Name
FROM dbo.Users u
WHERE u.Status = 1
WITH CHECK OPTION;
go
CREATE OR REPLACE VIEW recent_orders(id, name) AS
WITH recent AS (
    SELECT
        id,
        user_id
    FROM orders
    WHERE created_at > '2026-01-01'
)
SELECT
    r.id,
    u.name
FROM recent r
JOIN users u ON u.id = r.user_id;

CREATE MATERIALIZED VIEW IF NOT EXISTS totals AS
SELECT
    user_id,
    sum(price) AS total
FROM orders
GROUP BY user_id
WITH NO DATA;

CREATE VIEW numbers AS
VALUES
    (1, 'one'),
    (2, 'two');

CREATE VIEW everyone AS
(
    SELECT id
    FROM users
)
UNION ALL
SELECT id
FROM guests;

CREATE VIEW names AS SELECT name FROM users;
CREATE TEMPORARY TABLE copies AS
SELECT *
FROM users
WHERE status = 1;
