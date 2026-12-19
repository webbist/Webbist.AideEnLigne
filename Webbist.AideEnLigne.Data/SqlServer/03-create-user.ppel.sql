-- =====================================================================
-- Plateforme PPEL (Ping-Pong en Ligne) : compte d'exécution de l'API sur wmael_ppel.
-- Étape 3 : exécuter connecté à la base wmael_ppel, après 02-schema.sql (facultatif en local).
-- Lecture/écriture des données seulement (aucun droit DDL).
-- Ne jamais enregistrer de mot de passe réel dans ce fichier.
-- =====================================================================

DECLARE @MotDePasse nvarchar(128) = N'CHANGEZ-MOI'; -- mot de passe fort, à ranger dans Key Vault (secret sql-wmael-ppel)

IF @MotDePasse = N'CHANGEZ-MOI'
	THROW 50001, N'Renseigner @MotDePasse avant d''exécuter.', 1;

IF DATABASE_PRINCIPAL_ID(N'wmael_ppel_app') IS NULL
BEGIN
	DECLARE @Sql nvarchar(max) = N'CREATE USER [wmael_ppel_app] WITH PASSWORD = ' + QUOTENAME(@MotDePasse, '''');
	EXEC(@Sql);
END;

ALTER ROLE db_datareader ADD MEMBER [wmael_ppel_app];
ALTER ROLE db_datawriter ADD MEMBER [wmael_ppel_app];
GO
