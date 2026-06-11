using DocuExplorerWeb.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocuExplorerWeb.Controllers;

[Authorize]
public class PapeleraController(IDocumentoService service) : BaseController
{
    public async Task<IActionResult> Index() => View(await service.ListarAsync(eliminados: true));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(int id)
    {
        try
        {
            await service.RestaurarAsync(id, UsuarioId);
            TempData["Exito"] = "Documento restaurado correctamente.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or KeyNotFoundException)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
