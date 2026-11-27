using System.Data;
using System.Reflection;
using static Datos.ProteccionDBNull;

namespace Entidades.Modelos
{
    public class AutoConstruible
    {
        public void ConstruirDesdeDataRow(DataRow entrada)
        {
            Type tipoDeDato = this.GetType();
            foreach (PropertyInfo propiedad in tipoDeDato.GetProperties())
            {
                // Aquí puedes implementar la lógica para asignar valores a las propiedades desde un DataRow
                // Por ejemplo, podrías usar propiedad.SetValue(this, valor) para asignar un valor a la propiedad

                try
                {
                    propiedad.SetValue(this, VigilarNull(entrada[propiedad.Name]));
                }
                catch (Exception x)
                {
                    Console.WriteLine(x.Message);         
                }
            }
        }
    }
}
