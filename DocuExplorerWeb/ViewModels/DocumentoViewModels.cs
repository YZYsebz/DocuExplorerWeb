using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DocuExplorerWeb.ViewModels;

public class DocumentoCreateViewModel
{
    [Required, StringLength(180)]
    public string Titulo { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Descripcion { get; set; }
    [Required, Display(Name = "Carpeta")]
    public int IdCarpeta { get; set; }
    [Required, Display(Name = "Archivo")]
    public IFormFile? Archivo { get; set; }
    [Display(Name = "Etiquetas")]
    public List<int> EtiquetasSeleccionadas { get; set; } = [];
    public IEnumerable<SelectListItem> Carpetas { get; set; } = [];
    public IEnumerable<SelectListItem> Etiquetas { get; set; } = [];
}

public class DocumentoEditViewModel
{
    public int IdDocumento { get; set; }
    [Required, StringLength(180)]
    public string Titulo { get; set; } = string.Empty;
    [StringLength(1000)]
    public string? Descripcion { get; set; }
    [Required, Display(Name = "Carpeta")]
    public int IdCarpeta { get; set; }
    [Required, Display(Name = "Estado")]
    public int IdEstadoDocumento { get; set; }
    public List<int> EtiquetasSeleccionadas { get; set; } = [];
    public IEnumerable<SelectListItem> Carpetas { get; set; } = [];
    public IEnumerable<SelectListItem> Estados { get; set; } = [];
    public IEnumerable<SelectListItem> Etiquetas { get; set; } = [];
}

public class DocumentoSearchViewModel
{
    [Display(Name = "Texto")]
    public string? Texto { get; set; }
    [Display(Name = "Tipo")]
    public int? IdTipoDocumento { get; set; }
    [Display(Name = "Carpeta")]
    public int? IdCarpeta { get; set; }
    [Display(Name = "Etiqueta")]
    public int? IdEtiqueta { get; set; }
    [Display(Name = "Estado")]
    public int? IdEstadoDocumento { get; set; }
    [DataType(DataType.Date), Display(Name = "Desde")]
    public DateTime? FechaInicial { get; set; }
    [DataType(DataType.Date), Display(Name = "Hasta")]
    public DateTime? FechaFinal { get; set; }
    [Display(Name = "Usuario")]
    public int? IdUsuarioCreador { get; set; }
    public IEnumerable<SelectListItem> Tipos { get; set; } = [];
    public IEnumerable<SelectListItem> Carpetas { get; set; } = [];
    public IEnumerable<SelectListItem> Etiquetas { get; set; } = [];
    public IEnumerable<SelectListItem> Estados { get; set; } = [];
    public IEnumerable<SelectListItem> Usuarios { get; set; } = [];
    public IEnumerable<Models.Documento> Resultados { get; set; } = [];
}
