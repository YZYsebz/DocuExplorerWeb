USE [DocuExplorerDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO

INSERT INTO Roles (NombreRol, Descripcion, Activo)
SELECT v.NombreRol, v.Descripcion, 1
FROM (VALUES
    (N'Administrador', N'Acceso completo al sistema'),
    (N'Usuario', N'Usuario operativo')
) v(NombreRol, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM Roles r WHERE r.NombreRol = v.NombreRol);
GO

DECLARE @IdRolAdmin int = (SELECT IdRol FROM Roles WHERE NombreRol = N'Administrador');
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Correo = N'admin@docuexplorer.local')
BEGIN
    INSERT INTO Usuarios (IdRol, NombreUsuario, Correo, PasswordHash, FechaRegistro, Activo)
    VALUES (
        @IdRolAdmin,
        N'Administrador',
        N'admin@docuexplorer.local',
        N'$2a$11$h7u8zIs14DwHY945nYJAselRkB8uamWtQytk1JkpkRdBeagLd9dHC',
        SYSUTCDATETIME(),
        1
    );
END;
GO

INSERT INTO TiposDocumento (NombreTipo, Extension, MimeType, Icono, Activo)
SELECT v.NombreTipo, v.Extension, v.MimeType, v.Icono, 1
FROM (VALUES
    (N'TXT', N'.txt', N'text/plain', N'TXT'),
    (N'PDF', N'.pdf', N'application/pdf', N'PDF'),
    (N'DOCX', N'.docx', N'application/vnd.openxmlformats-officedocument.wordprocessingml.document', N'DOCX')
) v(NombreTipo, Extension, MimeType, Icono)
WHERE NOT EXISTS (SELECT 1 FROM TiposDocumento t WHERE t.Extension = v.Extension);
GO

INSERT INTO EstadosDocumento (NombreEstado, Descripcion, Activo)
SELECT v.NombreEstado, v.Descripcion, 1
FROM (VALUES
    (N'Activo', N'Documento disponible'),
    (N'Eliminado', N'Documento en papelera'),
    (N'Archivado', N'Documento archivado')
) v(NombreEstado, Descripcion)
WHERE NOT EXISTS (SELECT 1 FROM EstadosDocumento e WHERE e.NombreEstado = v.NombreEstado);
GO

INSERT INTO AccionesHistorial (NombreAccion, Descripcion)
SELECT v.NombreAccion, v.NombreAccion
FROM (VALUES
    (N'Crear documento'), (N'Editar documento'), (N'Eliminar documento'),
    (N'Restaurar documento'), (N'Mover documento'), (N'Asignar etiqueta'),
    (N'Quitar etiqueta'), (N'Crear carpeta'), (N'Editar carpeta'),
    (N'Eliminar carpeta'), (N'Crear etiqueta'), (N'Editar etiqueta'),
    (N'Eliminar etiqueta'), (N'Descargar documento'), (N'Buscar documento')
) v(NombreAccion)
WHERE NOT EXISTS (
    SELECT 1 FROM AccionesHistorial a WHERE a.NombreAccion = v.NombreAccion
);
GO

DECLARE @IdUsuarioAdmin int = (
    SELECT IdUsuario FROM Usuarios WHERE Correo = N'admin@docuexplorer.local'
);
INSERT INTO Carpetas (
    IdCarpetaPadre, IdUsuarioCreador, NombreCarpeta, Descripcion,
    FechaCreacion, FechaModificacion, Activa
)
SELECT NULL, @IdUsuarioAdmin, v.NombreCarpeta, v.Descripcion,
       SYSUTCDATETIME(), SYSUTCDATETIME(), 1
FROM (VALUES
    (N'Documentos', N'Carpeta principal'),
    (N'Escuela', NULL),
    (N'Trabajo', NULL),
    (N'Personal', NULL)
) v(NombreCarpeta, Descripcion)
WHERE NOT EXISTS (
    SELECT 1 FROM Carpetas c
    WHERE c.NombreCarpeta = v.NombreCarpeta
      AND c.IdCarpetaPadre IS NULL
      AND c.Activa = 1
);
GO

INSERT INTO Etiquetas (NombreEtiqueta, Color, Descripcion, Activa)
SELECT v.NombreEtiqueta, v.Color, NULL, 1
FROM (VALUES
    (N'Importante', N'#dc3545'),
    (N'Proyecto', N'#0d6efd'),
    (N'Tarea', N'#6f42c1'),
    (N'Pendiente', N'#ffc107'),
    (N'Final', N'#198754')
) v(NombreEtiqueta, Color)
WHERE NOT EXISTS (
    SELECT 1 FROM Etiquetas e WHERE e.NombreEtiqueta = v.NombreEtiqueta
);
GO
