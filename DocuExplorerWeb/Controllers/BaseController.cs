using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace DocuExplorerWeb.Controllers;

public abstract class BaseController : Controller
{
    protected int UsuarioId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("La sesión no contiene un usuario válido."));

    protected IActionResult ErrorOperacion(Exception exception, string action, object? routeValues = null)
    {
        TempData["Error"] = exception.Message;
        return RedirectToAction(action, routeValues);
    }
}
