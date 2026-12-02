USE [master];
GO

CREATE LOGIN [PanteleimonApiUser]
    WITH PASSWORD = N'Password',
         DEFAULT_DATABASE = [PanteleimonDev],
         CHECK_EXPIRATION = OFF,
         CHECK_POLICY = OFF;
GO

ALTER LOGIN [PanteleimonApiUser] ENABLE;
GO

USE [PanteleimonDev];
GO

CREATE USER [PanteleimonApiUser] FOR LOGIN [PanteleimonApiUser];
GO

ALTER ROLE [db_datareader] ADD MEMBER [PanteleimonApiUser];
ALTER ROLE [db_datawriter] ADD MEMBER [PanteleimonApiUser];
ALTER ROLE [db_ddladmin] ADD MEMBER [PanteleimonApiUser];
GO