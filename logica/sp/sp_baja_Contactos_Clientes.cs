using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_baja_Contactos_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Contactos_Clientes_a_dar_de_baja;

        public sp_baja_Contactos_Clientes(int ID_Contactos_Clientes) : base("sp_baja_Contactos_Clientes")
        {
            ID_Contactos_Clientes_a_dar_de_baja = ID_Contactos_Clientes;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Contactos_Clientes
                new SqlParameter("@ID_Contactos_Clientes", ID_Contactos_Clientes_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
