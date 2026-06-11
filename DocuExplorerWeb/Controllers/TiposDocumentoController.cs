using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class TiposDocumentoController(ITipoDocumentoService service) : Controller
{
    public async Task<IActionResult> Index(string? buscar)
    {
        var tipos = await service.ListarAsync();
        if (!string.IsNullOrWhiteSpace(buscar))
            tipos = tipos.Where(x => x.NombreTipo.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                x.Extension.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Buscar"] = buscar;
        return View(tipos);
    }

    public async Task<IActionResult> Details(int id)
    {
        var tipo = await service.ObtenerAsync(id);
        return tipo is null ? NotFound() : View(tipo);
    }

    [HttpGet]
    public IActionResult Create() => View(new TipoDocumento());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TipoDocumento tipo)
    {
        ModelState.Remove(nameof(TipoDocumento.Documentos));
        if (!ModelState.IsValid) return View(tipo);
        try
        {
            await service.CrearAsync(tipo);
            TempData["Exito"] = "Tipo de documento creado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(tipo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tipo = await service.ObtenerAsync(id);
        return tipo is null ? NotFound() : View(tipo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TipoDocumento tipo)
    {
        ModelState.Remove(nameof(TipoDocumento.Documentos));
        if (!ModelState.IsValid) return View(tipo);
        try
        {
            await service.EditarAsync(tipo);
            TempData["Exito"] = "Tipo de documento actualizado.";
            return RedirectToAction(nameof(Details), new { id = tipo.IdTipoDocumento });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(tipo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var tipo = await service.ObtenerAsync(id);
        return tipo is null ? NotFound() : View(tipo);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.DesactivarAsync(id);
            TempData["Exito"] = "Tipo de documento desactivado.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
