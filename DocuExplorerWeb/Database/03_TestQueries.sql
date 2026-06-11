USE [DocuExplorerDB];
GO

-- 1. Documentos con tipo, carpeta, estado y usuario.
SELECT d.IdDocumento, d.Titulo, t.NombreTipo, c.NombreCarpeta,
       e.NombreEstado, u.NombreUsuario, d.FechaCreacion
FROM Documentos d
INNER JOIN TiposDocumento t ON t.IdTipoDocumento = d.IdTipoDocumento
INNER JOIN Carpetas c ON c.IdCarpeta = d.IdCarpeta
INNER JOIN EstadosDocumento e ON e.IdEstadoDocumento = d.IdEstadoDocumento
INNER JOIN Usuarios u ON u.IdUsuario = d.IdUsuarioCreador
ORDER BY d.FechaCreacion DESC;
GO

-- 2. Documentos con etiquetas.
SELECT d.Titulo, e.NombreEtiqueta, de.FechaAsignacion
FROM DocumentoEtiquetas de
INNER JOIN Documentos d ON d.IdDocumento = de.IdDocumento
INNER JOIN Etiquetas e ON e.IdEtiqueta = de.IdEtiqueta
ORDER BY d.Titulo, e.NombreEtiqueta;
GO

-- 3. Historial por documento.
SELECT d.Titulo, h.FechaAccion, a.NombreAccion, u.NombreUsuario,
       h.DescripcionAccion, h.ValorAnterior, h.ValorNuevo
FROM HistorialDocumentos h
INNER JOIN AccionesHistorial a ON a.IdAccionHistorial = h.IdAccionHistorial
INNER JOIN Usuarios u ON u.IdUsuario = h.IdUsuario
LEFT JOIN Documentos d ON d.IdDocumento = h.IdDocumento
ORDER BY h.FechaAccion DESC;
GO

-- 4. Documentos eliminados.
SELECT d.IdDocumento, d.Titulo, d.FechaEliminacion, c.NombreCarpeta
FROM Documentos d
INNER JOIN EstadosDocumento e ON e.IdEstadoDocumento = d.IdEstadoDocumento
INNER JOIN Carpetas c ON c.IdCarpeta = d.IdCarpeta
WHERE e.NombreEstado = N'Eliminado' AND d.Activo = 0;
GO

-- 5. Carpetas con cantidad de documentos activos.
SELECT c.IdCarpeta, c.NombreCarpeta,
       COUNT(d.IdDocumento) AS CantidadDocumentosActivos
FROM Carpetas c
LEFT JOIN Documentos d ON d.IdCarpeta = c.IdCarpeta AND d.Activo = 1
WHERE c.Activa = 1
GROUP BY c.IdCarpeta, c.NombreCarpeta
ORDER BY c.NombreCarpeta;
GO

-- 6. Búsqueda por tipo.
SELECT d.IdDocumento, d.Titulo, t.NombreTipo, t.Extension
FROM Documentos d
INNER JOIN TiposDocumento t ON t.IdTipoDocumento = d.IdTipoDocumento
WHERE t.Extension = N'.pdf' AND d.Activo = 1;
GO

-- 7. Búsqueda por etiqueta.
SELECT d.IdDocumento, d.Titulo, e.NombreEtiqueta
FROM Documentos d
INNER JOIN DocumentoEtiquetas de ON de.IdDocumento = d.IdDocumento
INNER JOIN Etiquetas e ON e.IdEtiqueta = de.IdEtiqueta
WHERE e.NombreEtiqueta = N'Importante' AND d.Activo = 1;
GO
