IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Bookea')
BEGIN
    EXEC sp_executesql N'CREATE SCHEMA Bookea';
END
