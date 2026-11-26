using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entidades.Modelos;

[Table("Detalle_Notas_Credito_Clientes", Schema = "dbo")]
public class Detalle_Notas_Credito_Clientes : AutoConstruible
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_Detalle_Notas_Credito_Clientes { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser un ID válido.")]
    public int ID_Nota_Credito_Clientes { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser un ID válido.")]
    public int ID_Producto { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El campo {0} debe ser mayor a cero.")]
    public decimal Cantidad { get; set; }

    [MaxLength(20, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Unidad { get; set; }

    [MaxLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
    public string? Info { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio_unitario { get; set; }

    /// <summary>Calculado en C#, no se guarda en la base de datos.</summary>
    [NotMapped]
    public decimal Subtotal => Cantidad * Precio_unitario;
}
