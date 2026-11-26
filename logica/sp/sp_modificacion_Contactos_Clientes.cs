using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Contactos_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Contactos_Clientes modelo_a_modificar_en_bd;

        public sp_modificacion_Contactos_Clientes(Contactos_Clientes modelo) : base("sp_modificacion_Contactos_Clientes")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Contactos_Clientes, @ID_Cliente, @Nombre, @Telefono, @Sector, @Email
                new SqlParameter("@ID_Contactos_Clientes", modelo_a_modificar_en_bd.ID_Contactos_Clientes),
                new SqlParameter("@ID_Cliente", (object?)modelo_a_modificar_en_bd.ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Nombre", (object?)modelo_a_modificar_en_bd.Nombre ?? DBNull.Value),
                new SqlParameter("@Telefono", (object?)modelo_a_modificar_en_bd.Telefono ?? DBNull.Value),
                new SqlParameter("@Sector", (object?)modelo_a_modificar_en_bd.Sector ?? DBNull.Value),
                new SqlParameter("@Email", (object?)modelo_a_modificar_en_bd.Email ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
