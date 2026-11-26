using Microsoft.Data.SqlClient;

namespace logica.sp
{
    /// Baja lógica (Activo = 0).
    public class sp_baja_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Nota_Credito_Clientes_a_dar_de_baja;

        public sp_baja_Notas_Credito_Clientes(int ID_Nota_Credito_Clientes) : base("sp_baja_Notas_Credito_Clientes")
        {
            ID_Nota_Credito_Clientes_a_dar_de_baja = ID_Nota_Credito_Clientes;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Nota_Credito_Clientes
                new SqlParameter("@ID_Nota_Credito_Clientes", ID_Nota_Credito_Clientes_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
