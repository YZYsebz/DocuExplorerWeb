USE [DocuExplorerDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/*
    Usuario operativo para DocuExplorerWeb

    Correo:     usuario@docuexplorer.local
    Contrasena: Usuario123*

    La aplicacion valida PasswordHash mediante BCrypt.Net-Next.
    Para usar otra contrasena, genere un nuevo hash BCrypt en la aplicacion
    y reemplace el valor de @PasswordHash.
*/

DECLARE @NombreUsuario nvarchar(100) = N'Usuario Operativo';
DECLARE @Correo nvarchar(150) = N'usuario@docuexplorer.local';
DECLARE @PasswordHash nvarchar(255) =
    N'$2a$11$RvlBIWLtS/wFzJVep1gXUOJhU9vkGnxABcSYBM.WYNcFNTRXJoABi';
DECLARE @NombreRol nvarchar(50) = N'Usuario';

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (
        SELECT 1
        FROM Roles
        WHERE NombreRol = @NombreRol
    )
    BEGIN
        INSERT INTO Roles (NombreRol, Descripcion, Activo)
        VALUES (@NombreRol, N'Usuario operativo', 1);
    END;

    DECLARE @IdRol int = (
        SELECT IdRol
        FROM Roles
        WHERE NombreRol = @NombreRol
          AND Activo = 1
    );

    IF @IdRol IS NULL
        THROW 50001, 'El rol Usuario existe, pero se encuentra inactivo.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM Usuarios
        WHERE Correo = @Correo
    )
    BEGIN
        INSERT INTO Usuarios (
            IdRol,
            NombreUsuario,
            Correo,
            PasswordHash,
            FechaRegistro,
            Activo
        )
        VALUES (
            @IdRol,
            @NombreUsuario,
            @Correo,
            @PasswordHash,
            SYSUTCDATETIME(),
            1
        );

        PRINT N'Usuario creado correctamente.';
    END
    ELSE
    BEGIN
        PRINT N'El usuario ya existe; no se realizaron cambios.';
    END;

    COMMIT TRANSACTION;

    SELECT
        u.IdUsuario,
        u.NombreUsuario,
        u.Correo,
        r.NombreRol,
        u.FechaRegistro,
        u.Activo
    FROM Usuarios AS u
    INNER JOIN Roles AS r ON r.IdRol = u.IdRol
    WHERE u.Correo = @Correo;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
