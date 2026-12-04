-- SELECT
--     DB_NAME() AS BaseDeDatos,
--     SUSER_SNAME() AS Usuario,
--     GETDATE() AS FechaServidor
-- ;
-- 

-- SELECT GETDATE();

-- CREATE USER [sapps] FROM EXTERNAL PROVIDER;
-- ALTER ROLE db_datareader ADD MEMBER [sapps];

--Server=tcp:free-suzdalenko.database.windows.net,1433;Database=free-sql-db-4238231;Authentication=Active Directory Managed Identity;Encrypt=True;TrustServerCertificate=False;

SELECT
    TABLE_SCHEMA,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_SCHEMA, TABLE_NAME
;

SELECT * FROM dbo.Users
;


-- CREATE USER [sapps] FROM EXTERNAL PROVIDER;

ALTER ROLE db_datareader ADD MEMBER [sapps];
ALTER ROLE db_datawriter ADD MEMBER [sapps];