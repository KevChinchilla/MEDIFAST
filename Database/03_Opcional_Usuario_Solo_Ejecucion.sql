/* MediFast - OPCIONAL
   Crea el usuario medifast_app que solo puede ejecutar procedimientos.
   No hace falta para que el proyecto funcione.

   Cómo usarlo:
   1. En SSMS activar Consulta > Modo SQLCMD.
   2. Cambiar la clave de la línea :setvar (no subirla al repositorio).
   3. Ejecutar.
   4. En los secretos de MediFast.API poner la cadena de conexión con
      User Id=medifast_app;Password=<la clave>;
   El servidor tiene que aceptar autenticación de SQL Server. */
:setvar ClaveAplicacion "CAMBIE_ESTA_CLAVE_ANTES_DE_EJECUTAR"
:on error exit

USE master;
GO
IF '$(ClaveAplicacion)' = 'CAMBIE_ESTA_CLAVE_ANTES_DE_EJECUTAR'
    THROW 51000, 'Cambie el valor de ClaveAplicacion antes de ejecutar el script.', 1;
GO
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'medifast_app')
    CREATE LOGIN medifast_app WITH PASSWORD = '$(ClaveAplicacion)', CHECK_POLICY = ON, DEFAULT_DATABASE = MediFast;
GO
USE MediFast;
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'medifast_app')
    CREATE USER medifast_app FOR LOGIN medifast_app;
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rol_medifast_app' AND type = 'R')
    CREATE ROLE rol_medifast_app;
GO
-- Solo puede ejecutar procedimientos, no tocar tablas directamente
GRANT EXECUTE ON SCHEMA::dbo TO rol_medifast_app;
DENY SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO rol_medifast_app;
GO
IF IS_ROLEMEMBER('rol_medifast_app', 'medifast_app') = 0
    ALTER ROLE rol_medifast_app ADD MEMBER medifast_app;
GO
-- Para revisar los permisos
SELECT pr.name AS Principal, pe.permission_name AS Permiso, pe.state_desc AS Estado
FROM sys.database_permissions pe JOIN sys.database_principals pr ON pr.principal_id = pe.grantee_principal_id
WHERE pr.name = N'rol_medifast_app';
GO
