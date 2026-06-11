using System.Diagnostics;
using DocuExplorerWeb.Data;
using DocuExplorerWeb.Models;
using DocuExplorerWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var modelo = new DashboardViewModel
        {
            DocumentosActivos = await db.Documentos.CountAsync(x => x.Activo),
            CarpetasActivas = await db.Carpetas.CountAsync(x => x.Activa),
            DocumentosEliminados = await db.Documentos.CountAsync(x => !x.Activo),
            EtiquetasActivas = await db.Etiquetas.CountAsync(x => x.Activa),
            DocumentosRecientes = await db.Documentos.AsNoTracking()
                .Include(x => x.TipoDocumento).Include(x => x.Carpeta)
                .Where(x => x.Activo).OrderByDescending(x => x.FechaCreacion)
                .Take(5).ToListAsync(),
            AccionesRecientes = await db.HistorialDocumentos.AsNoTracking()
                .Include(x => x.Usuario).Include(x => x.AccionHistorial)
                .OrderByDescending(x => x.FechaAccion).Take(8).ToListAsync()
        };
        return View(modelo);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
