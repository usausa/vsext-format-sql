-- table
CREATE /* a */ TABLE /* b */ Users /* c */ ( -- d
    -- e
    Id /* f */ int /* g */ NOT NULL /* h */, -- i
    /* j */ Name varchar(50) /* k */ DEFAULT /* l */ '' -- m
    /* n */, PRIMARY KEY /* o */ (Id) -- p
    -- q
) -- r
/* s */ WITHOUT ROWID; -- t
CREATE VIEW Names -- u
    AS -- v
-- w
SELECT Name /* x */
FROM Users /* y */
WITH CHECK OPTION; -- z
CREATE INDEX IX_Users_Name -- a
    -- b
    ON Users (Name) /* c */ WHERE /* d */ Id > 0 -- e
;
