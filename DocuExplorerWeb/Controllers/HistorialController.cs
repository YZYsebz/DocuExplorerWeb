using DocuExplorerWeb.Data;
using DocuExplorerWeb.Services.Interfaces;
using DocuExplorerWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class HistorialController(IHistorialService service, ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(HistorialSearchViewModel modelo)
    {
        var query = service.Consultar();
        if (modelo.IdUsuario.HasValue)
            query = query.Where(x => x.IdUsuario == modelo.IdUsuario);
        if (modelo.IdAccionHistorial.HasValue)
            query = query.Where(x => x.IdAccionHistorial == modelo.IdAccionHistorial);
        if (modelo.IdDocumento.HasValue)
            query = query.Where(x => x.IdDocumento == modelo.IdDocumento);
        if (modelo.FechaInicial.HasValue)
            query = query.Where(x => x.FechaAccion >= modelo.FechaInicial.Value.Date);
        if (modelo.FechaFinal.HasValue)
        {
            var fin = modelo.FechaFinal.Value.Date.AddDays(1);
            query = query.Where(x => x.FechaAccion < fin);
        }

        modelo.Resultados = await query.OrderByDescending(x => x.FechaAccion).Take(500).ToListAsync();
        modelo.Usuarios = await db.Usuarios.AsNoTracking().OrderBy(x => x.NombreUsuario)
            .Select(x => new SelectListItem(x.NombreUsuario, x.IdUsuario.ToString())).ToListAsync();
        modelo.Acciones = await db.AccionesHistorial.AsNoTracking().OrderBy(x => x.NombreAccion)
            .Select(x => new SelectListItem(x.NombreAccion, x.IdAccionHistorial.ToString())).ToListAsync();
        modelo.Documentos = await db.Documentos.AsNoTracking().OrderBy(x => x.Titulo)
            .Select(x => new SelectListItem(x.Titulo, x.IdDocumento.ToString())).ToListAsync();
        return View(modelo);
    }
}
