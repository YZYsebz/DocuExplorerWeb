USE [master];
GO

IF DB_ID(N'DocuExplorerDB') IS NULL
BEGIN
    CREATE DATABASE [DocuExplorerDB];
END;
GO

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

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [AccionesHistorial] (
    [IdAccionHistorial] int NOT NULL IDENTITY,
    [NombreAccion] nvarchar(80) NOT NULL,
    [Descripcion] nvarchar(250) NULL,
    CONSTRAINT [PK_AccionesHistorial] PRIMARY KEY ([IdAccionHistorial])
);
GO

CREATE TABLE [EstadosDocumento] (
    [IdEstadoDocumento] int NOT NULL IDENTITY,
    [NombreEstado] nvarchar(50) NOT NULL,
    [Descripcion] nvarchar(250) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_EstadosDocumento] PRIMARY KEY ([IdEstadoDocumento])
);
GO

CREATE TABLE [Etiquetas] (
    [IdEtiqueta] int NOT NULL IDENTITY,
    [NombreEtiqueta] nvarchar(80) NOT NULL,
    [Color] nvarchar(20) NULL,
    [Descripcion] nvarchar(300) NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Etiquetas] PRIMARY KEY ([IdEtiqueta])
);
GO

CREATE TABLE [Roles] (
    [IdRol] int NOT NULL IDENTITY,
    [NombreRol] nvarchar(50) NOT NULL,
    [Descripcion] nvarchar(250) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([IdRol])
);
GO

CREATE TABLE [TiposDocumento] (
    [IdTipoDocumento] int NOT NULL IDENTITY,
    [NombreTipo] nvarchar(80) NOT NULL,
    [Extension] nvarchar(10) NOT NULL,
    [MimeType] nvarchar(150) NOT NULL,
    [Icono] nvarchar(50) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_TiposDocumento] PRIMARY KEY ([IdTipoDocumento])
);
GO

CREATE TABLE [Usuarios] (
    [IdUsuario] int NOT NULL IDENTITY,
    [IdRol] int NOT NULL,
    [NombreUsuario] nvarchar(100) NOT NULL,
    [Correo] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [FechaRegistro] datetime2 NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([IdUsuario]),
    CONSTRAINT [FK_Usuarios_Roles_IdRol] FOREIGN KEY ([IdRol]) REFERENCES [Roles] ([IdRol]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Carpetas] (
    [IdCarpeta] int NOT NULL IDENTITY,
    [IdCarpetaPadre] int NULL,
    [IdUsuarioCreador] int NOT NULL,
    [NombreCarpeta] nvarchar(120) NOT NULL,
    [Descripcion] nvarchar(500) NULL,
    [FechaCreacion] datetime2 NOT NULL,
    [FechaModificacion] datetime2 NOT NULL,
    [Activa] bit NOT NULL,
    CONSTRAINT [PK_Carpetas] PRIMARY KEY ([IdCarpeta]),
    CONSTRAINT [CK_Carpetas_NoAutoReferencia] CHECK ([IdCarpetaPadre] IS NULL OR [IdCarpetaPadre] <> [IdCarpeta]),
    CONSTRAINT [FK_Carpetas_Carpetas_IdCarpetaPadre] FOREIGN KEY ([IdCarpetaPadre]) REFERENCES [Carpetas] ([IdCarpeta]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Carpetas_Usuarios_IdUsuarioCreador] FOREIGN KEY ([IdUsuarioCreador]) REFERENCES [Usuarios] ([IdUsuario]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Documentos] (
    [IdDocumento] int NOT NULL IDENTITY,
    [IdCarpeta] int NOT NULL,
    [IdTipoDocumento] int NOT NULL,
    [IdEstadoDocumento] int NOT NULL,
    [IdUsuarioCreador] int NOT NULL,
    [Titulo] nvarchar(180) NOT NULL,
    [Descripcion] nvarchar(1000) NULL,
    [NombreOriginalArchivo] nvarchar(255) NOT NULL,
    [FechaCreacion] datetime2 NOT NULL,
    [FechaModificacion] datetime2 NOT NULL,
    [FechaEliminacion] datetime2 NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Documentos] PRIMARY KEY ([IdDocumento]),
    CONSTRAINT [FK_Documentos_Carpetas_IdCarpeta] FOREIGN KEY ([IdCarpeta]) REFERENCES [Carpetas] ([IdCarpeta]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Documentos_EstadosDocumento_IdEstadoDocumento] FOREIGN KEY ([IdEstadoDocumento]) REFERENCES [EstadosDocumento] ([IdEstadoDocumento]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Documentos_TiposDocumento_IdTipoDocumento] FOREIGN KEY ([IdTipoDocumento]) REFERENCES [TiposDocumento] ([IdTipoDocumento]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Documentos_Usuarios_IdUsuarioCreador] FOREIGN KEY ([IdUsuarioCreador]) REFERENCES [Usuarios] ([IdUsuario]) ON DELETE NO ACTION
);
GO

CREATE TABLE [DocumentoArchivos] (
    [IdDocumentoArchivo] int NOT NULL IDENTITY,
    [IdDocumento] int NOT NULL,
    [RutaFisica] nvarchar(500) NOT NULL,
    [NombreGuardado] nvarchar(255) NOT NULL,
    [Extension] nvarchar(10) NOT NULL,
    [TamanioBytes] bigint NOT NULL,
    [HashArchivo] nvarchar(64) NOT NULL,
    [FechaCarga] datetime2 NOT NULL,
    [ContenidoTextoExtraido] nvarchar(max) NULL,
    CONSTRAINT [PK_DocumentoArchivos] PRIMARY KEY ([IdDocumentoArchivo]),
    CONSTRAINT [CK_DocumentoArchivo_Tamanio] CHECK ([TamanioBytes] > 0),
    CONSTRAINT [FK_DocumentoArchivos_Documentos_IdDocumento] FOREIGN KEY ([IdDocumento]) REFERENCES [Documentos] ([IdDocumento]) ON DELETE CASCADE
);
GO

CREATE TABLE [DocumentoEtiquetas] (
    [IdDocumento] int NOT NULL,
    [IdEtiqueta] int NOT NULL,
    [FechaAsignacion] datetime2 NOT NULL,
    CONSTRAINT [PK_DocumentoEtiquetas] PRIMARY KEY ([IdDocumento], [IdEtiqueta]),
    CONSTRAINT [FK_DocumentoEtiquetas_Documentos_IdDocumento] FOREIGN KEY ([IdDocumento]) REFERENCES [Documentos] ([IdDocumento]) ON DELETE CASCADE,
    CONSTRAINT [FK_DocumentoEtiquetas_Etiquetas_IdEtiqueta] FOREIGN KEY ([IdEtiqueta]) REFERENCES [Etiquetas] ([IdEtiqueta]) ON DELETE NO ACTION
);
GO

CREATE TABLE [HistorialDocumentos] (
    [IdHistorial] int NOT NULL IDENTITY,
    [IdUsuario] int NOT NULL,
    [IdDocumento] int NULL,
    [IdCarpeta] int NULL,
    [IdEtiqueta] int NULL,
    [IdAccionHistorial] int NOT NULL,
    [FechaAccion] datetime2 NOT NULL,
    [DescripcionAccion] nvarchar(1000) NOT NULL,
    [ValorAnterior] nvarchar(max) NULL,
    [ValorNuevo] nvarchar(max) NULL,
    CONSTRAINT [PK_HistorialDocumentos] PRIMARY KEY ([IdHistorial]),
    CONSTRAINT [FK_HistorialDocumentos_AccionesHistorial_IdAccionHistorial] FOREIGN KEY ([IdAccionHistorial]) REFERENCES [AccionesHistorial] ([IdAccionHistorial]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HistorialDocumentos_Carpetas_IdCarpeta] FOREIGN KEY ([IdCarpeta]) REFERENCES [Carpetas] ([IdCarpeta]) ON DELETE SET NULL,
    CONSTRAINT [FK_HistorialDocumentos_Documentos_IdDocumento] FOREIGN KEY ([IdDocumento]) REFERENCES [Documentos] ([IdDocumento]) ON DELETE SET NULL,
    CONSTRAINT [FK_HistorialDocumentos_Etiquetas_IdEtiqueta] FOREIGN KEY ([IdEtiqueta]) REFERENCES [Etiquetas] ([IdEtiqueta]) ON DELETE SET NULL,
    CONSTRAINT [FK_HistorialDocumentos_Usuarios_IdUsuario] FOREIGN KEY ([IdUsuario]) REFERENCES [Usuarios] ([IdUsuario]) ON DELETE NO ACTION
);
GO

CREATE UNIQUE INDEX [IX_AccionesHistorial_NombreAccion] ON [AccionesHistorial] ([NombreAccion]);
GO

CREATE UNIQUE INDEX [IX_Carpetas_IdCarpetaPadre_NombreCarpeta] ON [Carpetas] ([IdCarpetaPadre], [NombreCarpeta]) WHERE [Activa] = 1;
GO

CREATE INDEX [IX_Carpetas_IdUsuarioCreador] ON [Carpetas] ([IdUsuarioCreador]);
GO

CREATE INDEX [IX_Carpetas_NombreCarpeta] ON [Carpetas] ([NombreCarpeta]);
GO

CREATE INDEX [IX_DocumentoArchivos_HashArchivo] ON [DocumentoArchivos] ([HashArchivo]);
GO

CREATE UNIQUE INDEX [IX_DocumentoArchivos_IdDocumento] ON [DocumentoArchivos] ([IdDocumento]);
GO

CREATE INDEX [IX_DocumentoEtiquetas_IdEtiqueta] ON [DocumentoEtiquetas] ([IdEtiqueta]);
GO

CREATE INDEX [IX_Documentos_IdCarpeta] ON [Documentos] ([IdCarpeta]);
GO

CREATE UNIQUE INDEX [IX_Documentos_IdCarpeta_Titulo] ON [Documentos] ([IdCarpeta], [Titulo]) WHERE [Activo] = 1;
GO

CREATE INDEX [IX_Documentos_IdEstadoDocumento] ON [Documentos] ([IdEstadoDocumento]);
GO

CREATE INDEX [IX_Documentos_IdTipoDocumento] ON [Documentos] ([IdTipoDocumento]);
GO

CREATE INDEX [IX_Documentos_IdUsuarioCreador] ON [Documentos] ([IdUsuarioCreador]);
GO

CREATE INDEX [IX_Documentos_Titulo] ON [Documentos] ([Titulo]);
GO

CREATE UNIQUE INDEX [IX_EstadosDocumento_NombreEstado] ON [EstadosDocumento] ([NombreEstado]);
GO

CREATE UNIQUE INDEX [IX_Etiquetas_NombreEtiqueta] ON [Etiquetas] ([NombreEtiqueta]);
GO

CREATE INDEX [IX_HistorialDocumentos_FechaAccion] ON [HistorialDocumentos] ([FechaAccion]);
GO

CREATE INDEX [IX_HistorialDocumentos_IdAccionHistorial] ON [HistorialDocumentos] ([IdAccionHistorial]);
GO

CREATE INDEX [IX_HistorialDocumentos_IdCarpeta] ON [HistorialDocumentos] ([IdCarpeta]);
GO

CREATE INDEX [IX_HistorialDocumentos_IdDocumento] ON [HistorialDocumentos] ([IdDocumento]);
GO

CREATE INDEX [IX_HistorialDocumentos_IdEtiqueta] ON [HistorialDocumentos] ([IdEtiqueta]);
GO

CREATE INDEX [IX_HistorialDocumentos_IdUsuario] ON [HistorialDocumentos] ([IdUsuario]);
GO

CREATE UNIQUE INDEX [IX_Roles_NombreRol] ON [Roles] ([NombreRol]);
GO

CREATE UNIQUE INDEX [IX_TiposDocumento_Extension] ON [TiposDocumento] ([Extension]);
GO

CREATE UNIQUE INDEX [IX_Usuarios_Correo] ON [Usuarios] ([Correo]);
GO

CREATE INDEX [IX_Usuarios_IdRol] ON [Usuarios] ([IdRol]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260610043853_InitialCreate', N'8.0.13');
GO

COMMIT;
GO
