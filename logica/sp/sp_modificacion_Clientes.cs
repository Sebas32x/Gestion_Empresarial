using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Clientes modelo_a_modificar_en_bd;

        public sp_modificacion_Clientes(Clientes modelo) : base("sp_modificacion_Clientes")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Cliente, @Nombre, @Razon_social, @CUIT_DNI, @Limite_Credito, @Descuento_general, @Activo
                new SqlParameter("@ID_Cliente", modelo_a_modificar_en_bd.ID_Cliente),
                new SqlParameter("@Nombre", modelo_a_modificar_en_bd.Nombre),
                new SqlParameter("@Razon_social", (object?)modelo_a_modificar_en_bd.Razon_social ?? DBNull.Value),
                new SqlParameter("@CUIT_DNI", (object?)modelo_a_modificar_en_bd.CUIT_DNI ?? DBNull.Value),
                new SqlParameter("@Limite_Credito", (object?)modelo_a_modificar_en_bd.Limite_Credito ?? DBNull.Value),
                new SqlParameter("@Descuento_general", (object?)modelo_a_modificar_en_bd.Descuento_general ?? DBNull.Value),
                new SqlParameter("@Activo", (object?)modelo_a_modificar_en_bd.Activo ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
