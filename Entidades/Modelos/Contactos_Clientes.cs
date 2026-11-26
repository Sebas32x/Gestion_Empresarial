using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Contactos_Clientes", Schema = "dbo")]
public class Contactos_Clientes : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Contactos_Clientes { get; set; }

    public int? ID_Cliente { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")][MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Nombre { get; set; }

    [MaxLength(20, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Telefono { get; set; }

    [MaxLength(20, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Sector { get; set; }

    [MaxLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    [EmailAddress(ErrorMessage = "El campo {0} no tiene un formato de correo válido.")]
    public string? Email { get; set; }
}
