-- table
create /* a */ table /* b */ Users /* c */ ( -- d
    -- e
    Id /* f */ int /* g */ not null /* h */, -- i
    /* j */ Name varchar(50) /* k */ default /* l */ '' -- m
    /* n */ , primary key /* o */ (Id) -- p
    -- q
) -- r
/* s */ without rowid; -- t
create view Names -- u
as -- v
-- w
select Name /* x */ from Users /* y */ with check option; -- z
create index IX_Users_Name -- a
-- b
on Users (Name) /* c */ where /* d */ Id > 0 -- e
;
