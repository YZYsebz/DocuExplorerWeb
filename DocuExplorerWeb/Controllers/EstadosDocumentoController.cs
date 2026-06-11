using DocuExplorerWeb.Models;
using DocuExplorerWeb.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class EstadosDocumentoController(IEstadoDocumentoService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync());

    public async Task<IActionResult> Details(int id)
    {
        var estado = await service.ObtenerAsync(id);
        return estado is null ? NotFound() : View(estado);
    }

    [HttpGet]
    public IActionResult Create() => View(new EstadoDocumento());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EstadoDocumento estado)
    {
        ModelState.Remove(nameof(EstadoDocumento.Documentos));
        if (!ModelState.IsValid) return View(estado);
        try
        {
            await service.CrearAsync(estado);
            TempData["Exito"] = "Estado creado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(estado);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var estado = await service.ObtenerAsync(id);
        return estado is null ? NotFound() : View(estado);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EstadoDocumento estado)
    {
        ModelState.Remove(nameof(EstadoDocumento.Documentos));
        if (!ModelState.IsValid) return View(estado);
        try
        {
            await service.EditarAsync(estado);
            TempData["Exito"] = "Estado actualizado.";
            return RedirectToAction(nameof(Details), new { id = estado.IdEstadoDocumento });
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(estado);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var estado = await service.ObtenerAsync(id);
        return estado is null ? NotFound() : View(estado);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.DesactivarAsync(id);
            TempData["Exito"] = "Estado desactivado.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
