using DocuExplorerWeb.Data;
using DocuExplorerWeb.Services.Interfaces;
using DocuExplorerWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class DocumentosController(
    IDocumentoService service,
    ICarpetaService carpetas,
    IEtiquetaService etiquetas,
    ITipoDocumentoService tipos,
    IEstadoDocumentoService estados,
    ApplicationDbContext db) : BaseController
{
    public async Task<IActionResult> Index(int? idCarpeta, string? buscar)
    {
        var documentos = await service.ListarAsync(idCarpeta);
        if (!string.IsNullOrWhiteSpace(buscar))
            documentos = documentos.Where(x => x.Titulo.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Buscar"] = buscar;
        ViewData["IdCarpeta"] = idCarpeta;
        ViewBag.Carpetas = await carpetas.ListarAsync();
        return View(documentos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var documento = await service.ObtenerAsync(id);
        return documento is null ? NotFound() : View(documento);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? idCarpeta)
    {
        var modelo = new DocumentoCreateViewModel { IdCarpeta = idCarpeta ?? 0 };
        await CargarCreateAsync(modelo);
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(25 * 1024 * 1024)]
    public async Task<IActionResult> Create(DocumentoCreateViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarCreateAsync(modelo);
            return View(modelo);
        }
        try
        {
            var documento = await service.CrearAsync(modelo, UsuarioId);
            TempData["Exito"] = "Documento cargado correctamente.";
            return RedirectToAction(nameof(Details), new { id = documento.IdDocumento });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarCreateAsync(modelo);
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var documento = await service.ObtenerAsync(id);
        if (documento is null || !documento.Activo) return NotFound();
        var modelo = new DocumentoEditViewModel
        {
            IdDocumento = documento.IdDocumento,
            Titulo = documento.Titulo,
            Descripcion = documento.Descripcion,
            IdCarpeta = documento.IdCarpeta,
            IdEstadoDocumento = documento.IdEstadoDocumento,
            EtiquetasSeleccionadas = documento.DocumentoEtiquetas.Select(x => x.IdEtiqueta).ToList()
        };
        await CargarEditAsync(modelo);
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DocumentoEditViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarEditAsync(modelo);
            return View(modelo);
        }
        try
        {
            await service.EditarAsync(modelo, UsuarioId);
            TempData["Exito"] = "Documento actualizado correctamente.";
            return RedirectToAction(nameof(Details), new { id = modelo.IdDocumento });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarEditAsync(modelo);
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var documento = await service.ObtenerAsync(id);
        return documento is null ? NotFound() : View(documento);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.EliminarAsync(id, UsuarioId);
            TempData["Exito"] = "Documento enviado a la papelera.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Download(int id)
    {
        try
        {
            var archivo = await service.DescargarAsync(id, UsuarioId);
            return File(archivo.Stream, archivo.MimeType, archivo.Nombre);
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException or FileNotFoundException)
        {
            return ErrorOperacion(ex, nameof(Details), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] DocumentoSearchViewModel modelo)
    {
        await CargarBusquedaAsync(modelo);
        var tieneFiltros = !string.IsNullOrWhiteSpace(modelo.Texto) || modelo.IdTipoDocumento.HasValue ||
            modelo.IdCarpeta.HasValue || modelo.IdEtiqueta.HasValue || modelo.IdEstadoDocumento.HasValue ||
            modelo.IdUsuarioCreador.HasValue || modelo.FechaInicial.HasValue || modelo.FechaFinal.HasValue;
        modelo.Resultados = tieneFiltros
            ? await service.BuscarAsync(modelo, UsuarioId)
            : [];
        return View(modelo);
    }

    private async Task CargarCreateAsync(DocumentoCreateViewModel modelo)
    {
        modelo.Carpetas = (await carpetas.ListarAsync())
            .Select(x => new SelectListItem(x.NombreCarpeta, x.IdCarpeta.ToString()));
        modelo.Etiquetas = (await etiquetas.ListarAsync())
            .Select(x => new SelectListItem(x.NombreEtiqueta, x.IdEtiqueta.ToString()));
    }

    private async Task CargarEditAsync(DocumentoEditViewModel modelo)
    {
        modelo.Carpetas = (await carpetas.ListarAsync())
            .Select(x => new SelectListItem(x.NombreCarpeta, x.IdCarpeta.ToString()));
        modelo.Etiquetas = (await etiquetas.ListarAsync())
            .Select(x => new SelectListItem(x.NombreEtiqueta, x.IdEtiqueta.ToString()));
        modelo.Estados = (await estados.ListarAsync())
            .Where(x => x.Activo && (x.NombreEstado == "Activo" || x.NombreEstado == "Archivado"))
            .Select(x => new SelectListItem(x.NombreEstado, x.IdEstadoDocumento.ToString()));
    }

    private async Task CargarBusquedaAsync(DocumentoSearchViewModel modelo)
    {
        modelo.Tipos = (await tipos.ListarAsync()).Select(x => new SelectListItem(x.NombreTipo, x.IdTipoDocumento.ToString()));
        modelo.Carpetas = (await carpetas.ListarAsync()).Select(x => new SelectListItem(x.NombreCarpeta, x.IdCarpeta.ToString()));
        modelo.Etiquetas = (await etiquetas.ListarAsync()).Select(x => new SelectListItem(x.NombreEtiqueta, x.IdEtiqueta.ToString()));
        modelo.Estados = (await estados.ListarAsync()).Select(x => new SelectListItem(x.NombreEstado, x.IdEstadoDocumento.ToString()));
        modelo.Usuarios = await db.Usuarios.AsNoTracking().Where(x => x.Activo)
            .OrderBy(x => x.NombreUsuario)
            .Select(x => new SelectListItem(x.NombreUsuario, x.IdUsuario.ToString())).ToListAsync();
    }
}
