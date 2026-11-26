using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Direcciones_Clientes", Schema = "dbo")]
public class Direcciones_Clientes : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Direcciones_Clientes { get; set; }

    public int? ID_Cliente { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Calle { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El campo {0} no puede ser negativo.")]
    public int? Altura { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Localidad { get; set; }

    [MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Provincia { get; set; }

    [MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Pais { get; set; }

    [MaxLength(10, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Codigo_postal { get; set; }
}
