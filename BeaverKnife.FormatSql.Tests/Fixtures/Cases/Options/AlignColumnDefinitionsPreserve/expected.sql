CREATE TABLE Aligned (
    Id      bigint       NOT NULL GENERATED ALWAYS AS IDENTITY,
    Name    varchar(50)  NOT NULL DEFAULT '',
    Price   int          NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE Shifted (
    Id         bigint       NOT NULL,
    Name       varchar(50)  NOT NULL,
    CreatedAt  timestamp    NULL
);

CREATE TABLE Single (
    Id bigint NOT NULL,
    Name varchar(50) NULL
);

CREATE TABLE Tabs (
    Id      bigint      NOT NULL,
    Name    varchar(50) NOT NULL, -- name
    Total   AS (Id + 1)
);

CREATE TABLE Grown (
    Id         int                       NOT NULL,
    Name       text                      NOT NULL,
    CreatedAt  timestamp with time zone  NOT NULL
);
