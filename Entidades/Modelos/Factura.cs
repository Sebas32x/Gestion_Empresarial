using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Factura", Schema = "dbo")]
public class Factura : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Factura { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser un ID válido.")]
    public int ID_Cliente { get; set; }

    [MaxLength(10, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? campo_adicional { get; set; } = "RELLENO";

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public DateTime Fecha { get; set; } = DateTime.Now;
}
