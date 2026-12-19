-- =====================================================================
-- Plateforme PPEL (Ping-Pong en Ligne) : création de la base wmael_ppel.
-- Étape 1 : exécuter connecté à la base master. Suite : 02-schema.sql, puis 03-create-user.ppel.sql.
-- SCRIPT À USAGE UNIQUE. En local, mettre @Pool à vide.
-- =====================================================================

DECLARE @Base sysname = N'wmael_ppel';
DECLARE @Pool sysname = N'wmepool'; -- pool élastique des bases Webbist ; vide en local (SQL Server, LocalDB)
DECLARE @Sql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(@Base) +
	CASE WHEN @Pool = N'' THEN N'' ELSE N' (SERVICE_OBJECTIVE = ELASTIC_POOL(name = ' + QUOTENAME(@Pool) + N'))' END;

IF DB_ID(@Base) IS NULL
	EXEC(@Sql);
GO
