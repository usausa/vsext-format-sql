-- ユーザー
CREATE TABLE IF NOT EXISTS Users (
    -- 番号
    Id         bigint       NOT NULL  GENERATED ALWAYS AS IDENTITY,
    -- 名前
    Name       varchar(50)  NOT NULL  DEFAULT '',
    CreatedAt  timestamp    NOT NULL  DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id),
    UNIQUE (Name)
);
CREATE INDEX IF NOT EXISTS UsersCreatedAt ON Users (CreatedAt);
