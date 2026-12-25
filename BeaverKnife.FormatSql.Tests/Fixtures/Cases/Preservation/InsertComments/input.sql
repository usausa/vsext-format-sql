-- 追加
insert into Users -- 表
( -- 列
    Id, -- 番号
    /* 名前 */ Name
    -- 最後
) -- 列の後
values -- 値
( /*@ id */1, -- 番号
'A' /* 名前 */ )
-- 衝突
on conflict (Id) do nothing; -- 終わり
insert into Users (Id, Name) values
-- 1 件目
(1, 'A'), -- A
/* 2 件目 */ (2, 'B')
-- 後ろ
;
insert into
-- 表
Users (Id) -- 列
-- 元
select Id from Members
