create table Aligned (
    Id      bigint       not null generated always as identity,
    Name    varchar(50)  not null default '',
    Price   int          null,
    primary key (Id)
);

create table Shifted (
    Id        bigint       not null,
    Name      varchar(50) not null,
    CreatedAt timestamp    null
);

create table Single (
    Id bigint not null,
    Name varchar(50) null
);

create table Tabs (
	Id		bigint		not null,
	Name	varchar(50)	not null,	-- name
	Total	as (Id + 1)
);

create table Grown (
    Id    int   not null,
    Name  text  not null,
    CreatedAt timestamp with time zone not null
);
