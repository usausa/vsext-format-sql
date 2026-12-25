ALTER TABLE Users
    ADD   Age int  NULL ;

DROP TABLE   IF EXISTS Orders;
grant select,insert ON Users TO Reader;
SET   NOCOUNT ON;
DECLARE @Id int=1
SELECT  @Id;
EXEC dbo.UpdateUser  @Id=1, @Name = N'a';
BEGIN TRAN;
UPDATE STATISTICS   Users;
COMMIT;
