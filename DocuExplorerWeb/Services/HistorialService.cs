using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Services;

public class HistorialService(ApplicationDbContext db) : IHistorialService
{
    public IQueryable<HistorialDocumento> Consultar() =>
        db.HistorialDocumentos.AsNoTracking()
            .Include(x => x.Usuario)
            .Include(x => x.AccionHistorial)
            .Include(x => x.Documento)
            .Include(x => x.Carpeta)
            .Include(x => x.Etiqueta);

    public async Task RegistrarAsync(string accion, int idUsuario, string descripcion,
        int? idDocumento = null, int? idCarpeta = null, int? idEtiqueta = null,
        string? valorAnterior = null, string? valorNuevo = null)
    {
        var idAccion = await db.AccionesHistorial
            .Where(x => x.NombreAccion == accion)
            .Select(x => x.IdAccionHistorial)
            .SingleAsync();

        db.HistorialDocumentos.Add(new HistorialDocumento
        {
            IdUsuario = idUsuario,
            IdDocumento = idDocumento,
            IdCarpeta = idCarpeta,
            IdEtiqueta = idEtiqueta,
            IdAccionHistorial = idAccion,
            DescripcionAccion = descripcion,
            ValorAnterior = valorAnterior,
            ValorNuevo = valorNuevo
        });
        await db.SaveChangesAsync();
    }
}
