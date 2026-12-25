:setvar   Schema "dbo"
:r .\Tables.sql
GO

INSERT INTO $(Schema).Users (Id) VALUES (1);
GO 5
SELECT 1
/
