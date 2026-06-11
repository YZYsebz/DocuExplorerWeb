using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class EtiquetasController(IEtiquetaService service) : BaseController
{
    public async Task<IActionResult> Index(string? buscar)
    {
        var etiquetas = await service.ListarAsync(true);
        if (!string.IsNullOrWhiteSpace(buscar))
            etiquetas = etiquetas.Where(x => x.NombreEtiqueta.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewData["Buscar"] = buscar;
        return View(etiquetas);
    }

    public async Task<IActionResult> Details(int id)
    {
        var etiqueta = await service.ObtenerAsync(id);
        return etiqueta is null ? NotFound() : View(etiqueta);
    }

    [HttpGet]
    public IActionResult Create() => View(new Etiqueta { Color = "#0d6efd" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Etiqueta etiqueta)
    {
        ModelState.Remove(nameof(Etiqueta.DocumentoEtiquetas));
        ModelState.Remove(nameof(Etiqueta.Historial));
        if (!ModelState.IsValid) return View(etiqueta);
        try
        {
            await service.CrearAsync(etiqueta, UsuarioId);
            TempData["Exito"] = "Etiqueta creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(etiqueta);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var etiqueta = await service.ObtenerAsync(id);
        return etiqueta is null ? NotFound() : View(etiqueta);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Etiqueta etiqueta)
    {
        ModelState.Remove(nameof(Etiqueta.DocumentoEtiquetas));
        ModelState.Remove(nameof(Etiqueta.Historial));
        if (!ModelState.IsValid) return View(etiqueta);
        try
        {
            await service.EditarAsync(etiqueta, UsuarioId);
            TempData["Exito"] = "Etiqueta actualizada correctamente.";
            return RedirectToAction(nameof(Details), new { id = etiqueta.IdEtiqueta });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(etiqueta);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var etiqueta = await service.ObtenerAsync(id);
        return etiqueta is null ? NotFound() : View(etiqueta);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.EliminarAsync(id, UsuarioId);
            TempData["Exito"] = "Etiqueta desactivada correctamente.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
