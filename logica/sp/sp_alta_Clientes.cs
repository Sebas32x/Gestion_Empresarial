using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Clientes : Datos.ejecutorStoredProcedure
    {
        private Clientes modelo_a_cargar_en_bd;

        public sp_alta_Clientes(Clientes modelo) : base("sp_alta_Clientes")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Cliente)
        {
            ///Sale el paramtro de salida ID_Cliente
            var parametroId = new SqlParameter("@ID_Cliente", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Cliente
                //IN: @Nombre, @Razon_social, @CUIT_DNI, @Limite_Credito, @Descuento_general, @Activo
                parametroId,
                new SqlParameter("@Nombre", modelo_a_cargar_en_bd.Nombre),
                new SqlParameter("@Razon_social", (object?)modelo_a_cargar_en_bd.Razon_social ?? DBNull.Value),
                new SqlParameter("@CUIT_DNI", (object?)modelo_a_cargar_en_bd.CUIT_DNI ?? DBNull.Value),
                new SqlParameter("@Limite_Credito", (object?)modelo_a_cargar_en_bd.Limite_Credito ?? DBNull.Value),
                new SqlParameter("@Descuento_general", (object?)modelo_a_cargar_en_bd.Descuento_general ?? DBNull.Value),
                new SqlParameter("@Activo", (object?)modelo_a_cargar_en_bd.Activo ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Cliente = (int)parametroId.Value;
        }
    }
}
