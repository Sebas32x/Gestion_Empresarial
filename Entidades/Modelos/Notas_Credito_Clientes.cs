using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Notas_Credito_Clientes", Schema = "dbo")]
public class Notas_Credito_Clientes : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Nota_Credito_Clientes { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser un ID válido.")]
    public int ID_Factura { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser un ID válido.")]
    public int ID_Cliente { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public int Numero_Nota_Credito { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    public bool Activo { get; set; } = true;
}
