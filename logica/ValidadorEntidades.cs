using System.ComponentModel.DataAnnotations;

namespace logica
{
    public static class ValidadorEntidades
    {
        // Valida cualquier entidad leyendo sus DataAnnotations
        // Devuelve true si es válida. Si no, "errores" trae los mensajes
        public static bool EsValida(object entidad, out List<string> errores)
        {
            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(entidad);

            // validateAllProperties: true es imprescindible; sin eso solo se evalúa [Required]
            bool esValida = Validator.TryValidateObject(entidad, contexto, resultados, validateAllProperties: true);

            errores = resultados.Select(r => r.ErrorMessage ?? "Error de validación.").ToList();
            return esValida;
        }
    }
}
