insert into
  Users (
    Id
    , Name
    , Kind
    , Status
    , Price
    , Rank
    , CreatedAt
    , UpdatedAt
    , Remarks
    , Deleted
  )
values
  (
    /*@ id */1
    , /*@ name */'A'
    , /*@ kind */'A'
    , /*@ status */1
    , 100
    , 1
    , CURRENT_TIMESTAMP
    , CURRENT_TIMESTAMP
    , ''
    , 0
  )
