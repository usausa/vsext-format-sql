SELECT
    U.ID,
    U.NAME AS USERNAME,
    "Kind",
    [Rank],
    Count(*) TOTAL,
    dateadd(DAY, 1, CREATED),
    TRUE
FROM DBO.USERS U WITH (NOLOCK)
JOIN #TEMP T
    ON T.[Key] = U.ID
    AND T.KEY = @Id
WHERE
    DATA.exist('/a') = 1
    AND KIND = /*@ kind */Kind
    AND /*# order */Id = :user.Name
ORDER BY USERNAME;
INSERT INTO USERS (ID, NAME) VALUES (1, NAME);
CREATE TABLE ORDERS (ID int, CONSTRAINT PK_ORDERS PRIMARY KEY (ID));
