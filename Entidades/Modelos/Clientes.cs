using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Clientes", Schema = "dbo")]
public class Clientes : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Cliente { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(40, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(50, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Razon_social { get; set; }

    [MaxLength(15, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? CUIT_DNI { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "El campo {0} no puede ser negativo.")]
    public decimal? Limite_Credito { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    [Range(0, 100, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    public decimal? Descuento_general { get; set; }

    public bool? Activo { get; set; } = true;
}
