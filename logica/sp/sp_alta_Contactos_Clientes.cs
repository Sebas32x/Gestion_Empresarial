using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Contactos_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Contactos_Clientes modelo_a_cargar_en_bd;

        public sp_alta_Contactos_Clientes(Contactos_Clientes modelo) : base("sp_alta_Contactos_Clientes")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Contactos_Clientes)
        {
            var parametroId = new SqlParameter("@ID_Contactos_Clientes", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Contactos_Clientes
                //IN: @ID_Cliente, @Nombre, @Telefono, @Sector, @Email
                parametroId,
                new SqlParameter("@ID_Cliente", (object?)modelo_a_cargar_en_bd.ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Nombre", (object?)modelo_a_cargar_en_bd.Nombre ?? DBNull.Value),
                new SqlParameter("@Telefono", (object?)modelo_a_cargar_en_bd.Telefono ?? DBNull.Value),
                new SqlParameter("@Sector", (object?)modelo_a_cargar_en_bd.Sector ?? DBNull.Value),
                new SqlParameter("@Email", (object?)modelo_a_cargar_en_bd.Email ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Contactos_Clientes = (int)parametroId.Value;
        }
    }
}
