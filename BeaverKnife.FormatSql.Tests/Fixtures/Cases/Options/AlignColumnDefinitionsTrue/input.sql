create table if not exists Users (
  Id bigint not null generated always as identity, -- 番号
  Name varchar(50) not null
  , Price numeric(10, 2) default 0,
  -- 日時
  CreatedAt timestamp with time zone not null default CURRENT_TIMESTAMP
  , primary key (Id)
);
