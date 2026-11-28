using System.ComponentModel.DataAnnotations;

namespace TiendaWeb.Models;

public class Estilo
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingresa el Nombre del Estilo")]
    [Display(Name = "Nombre Estilo")]
    public string Nombre { get; set; } = string.Empty;
}
