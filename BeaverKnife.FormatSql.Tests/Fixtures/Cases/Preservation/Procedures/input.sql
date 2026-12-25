CREATE PROCEDURE dbo.GetUsers
    @Age int=20
AS
BEGIN
  SELECT Id,Name FROM Users WHERE Age>=@Age;
  select count(*) from Orders
END
GO

SELECT 1;
