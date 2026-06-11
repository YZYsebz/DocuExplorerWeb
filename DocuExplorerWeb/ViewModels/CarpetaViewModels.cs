using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DocuExplorerWeb.ViewModels;

public class CarpetaCreateViewModel
{
    [Required, StringLength(120), Display(Name = "Nombre")]
    public string NombreCarpeta { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Descripcion { get; set; }
    [Display(Name = "Carpeta padre")]
    public int? IdCarpetaPadre { get; set; }
    public IEnumerable<SelectListItem> CarpetasPadre { get; set; } = [];
}

public class CarpetaEditViewModel : CarpetaCreateViewModel
{
    public int IdCarpeta { get; set; }
}
