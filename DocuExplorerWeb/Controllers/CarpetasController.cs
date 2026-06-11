using DocuExplorerWeb.Services.Interfaces;
using DocuExplorerWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class CarpetasController(ICarpetaService service) : BaseController
{
    public async Task<IActionResult> Index(string? buscar)
    {
        var carpetas = await service.ListarAsync();
        if (!string.IsNullOrWhiteSpace(buscar))
            carpetas = carpetas.Where(x => x.NombreCarpeta.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Buscar"] = buscar;
        return View(carpetas);
    }

    public async Task<IActionResult> Details(int id)
    {
        var carpeta = await service.ObtenerAsync(id);
        return carpeta is null ? NotFound() : View(carpeta);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var modelo = new CarpetaCreateViewModel();
        await CargarPadresAsync(modelo);
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarpetaCreateViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarPadresAsync(modelo);
            return View(modelo);
        }
        try
        {
            await service.CrearAsync(modelo, UsuarioId);
            TempData["Exito"] = "Carpeta creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarPadresAsync(modelo);
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var carpeta = await service.ObtenerAsync(id);
        if (carpeta is null) return NotFound();
        var modelo = new CarpetaEditViewModel
        {
            IdCarpeta = carpeta.IdCarpeta,
            NombreCarpeta = carpeta.NombreCarpeta,
            Descripcion = carpeta.Descripcion,
            IdCarpetaPadre = carpeta.IdCarpetaPadre
        };
        await CargarPadresAsync(modelo, id);
        return View(modelo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CarpetaEditViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarPadresAsync(modelo, modelo.IdCarpeta);
            return View(modelo);
        }
        try
        {
            await service.EditarAsync(modelo, UsuarioId);
            TempData["Exito"] = "Carpeta actualizada correctamente.";
            return RedirectToAction(nameof(Details), new { id = modelo.IdCarpeta });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarPadresAsync(modelo, modelo.IdCarpeta);
            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var carpeta = await service.ObtenerAsync(id);
        return carpeta is null ? NotFound() : View(carpeta);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.EliminarAsync(id, UsuarioId);
            TempData["Exito"] = "Carpeta desactivada correctamente.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarPadresAsync(CarpetaCreateViewModel modelo, int? excluir = null)
    {
        modelo.CarpetasPadre = (await service.ListarAsync())
            .Where(x => x.IdCarpeta != excluir)
            .Select(x => new SelectListItem(x.NombreCarpeta, x.IdCarpeta.ToString()));
    }
}
