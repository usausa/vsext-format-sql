CREATE TABLE IF NOT EXISTS Users (
    Id         bigint                    NOT NULL  GENERATED ALWAYS AS IDENTITY, -- 番号
    Name       varchar(50)               NOT NULL,
    Price      numeric(10, 2)                      DEFAULT 0,
    -- 日時
    CreatedAt  timestamp with time zone  NOT NULL  DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
);
