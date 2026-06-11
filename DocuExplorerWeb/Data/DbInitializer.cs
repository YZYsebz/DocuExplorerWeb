using DocuExplorerWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Rol { NombreRol = "Administrador", Descripcion = "Acceso completo al sistema" },
                new Rol { NombreRol = "Usuario", Descripcion = "Usuario operativo" });
            await db.SaveChangesAsync();
        }

        if (!await db.Usuarios.AnyAsync())
        {
            var rolAdmin = await db.Roles.SingleAsync(x => x.NombreRol == "Administrador");
            db.Usuarios.Add(new Usuario
            {
                IdRol = rolAdmin.IdRol,
                NombreUsuario = "Administrador",
                Correo = "admin@docuexplorer.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*")
            });
            await db.SaveChangesAsync();
        }

        if (!await db.TiposDocumento.AnyAsync())
        {
            db.TiposDocumento.AddRange(
                new TipoDocumento { NombreTipo = "TXT", Extension = ".txt", MimeType = "text/plain", Icono = "TXT" },
                new TipoDocumento { NombreTipo = "PDF", Extension = ".pdf", MimeType = "application/pdf", Icono = "PDF" },
                new TipoDocumento { NombreTipo = "DOCX", Extension = ".docx", MimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document", Icono = "DOCX" });
        }

        if (!await db.EstadosDocumento.AnyAsync())
        {
            db.EstadosDocumento.AddRange(
                new EstadoDocumento { NombreEstado = "Activo", Descripcion = "Documento disponible" },
                new EstadoDocumento { NombreEstado = "Eliminado", Descripcion = "Documento en papelera" },
                new EstadoDocumento { NombreEstado = "Archivado", Descripcion = "Documento archivado" });
        }

        if (!await db.AccionesHistorial.AnyAsync())
        {
            string[] acciones =
            [
                "Crear documento", "Editar documento", "Eliminar documento", "Restaurar documento",
                "Mover documento", "Asignar etiqueta", "Quitar etiqueta", "Crear carpeta",
                "Editar carpeta", "Eliminar carpeta", "Crear etiqueta", "Editar etiqueta",
                "Eliminar etiqueta", "Descargar documento", "Buscar documento"
            ];
            db.AccionesHistorial.AddRange(acciones.Select(x =>
                new AccionHistorial { NombreAccion = x, Descripcion = x }));
        }

        await db.SaveChangesAsync();

        var adminId = await db.Usuarios.Select(x => x.IdUsuario).FirstAsync();
        if (!await db.Carpetas.AnyAsync())
        {
            db.Carpetas.AddRange(
                new Carpeta { NombreCarpeta = "Documentos", Descripcion = "Carpeta principal", IdUsuarioCreador = adminId },
                new Carpeta { NombreCarpeta = "Escuela", IdUsuarioCreador = adminId },
                new Carpeta { NombreCarpeta = "Trabajo", IdUsuarioCreador = adminId },
                new Carpeta { NombreCarpeta = "Personal", IdUsuarioCreador = adminId });
        }

        if (!await db.Etiquetas.AnyAsync())
        {
            db.Etiquetas.AddRange(
                new Etiqueta { NombreEtiqueta = "Importante", Color = "#dc3545" },
                new Etiqueta { NombreEtiqueta = "Proyecto", Color = "#0d6efd" },
                new Etiqueta { NombreEtiqueta = "Tarea", Color = "#6f42c1" },
                new Etiqueta { NombreEtiqueta = "Pendiente", Color = "#ffc107" },
                new Etiqueta { NombreEtiqueta = "Final", Color = "#198754" });
        }

        await db.SaveChangesAsync();
    }
}
