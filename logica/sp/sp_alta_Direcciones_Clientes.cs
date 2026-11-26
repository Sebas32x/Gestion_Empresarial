using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Direcciones_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Direcciones_Clientes modelo_a_cargar_en_bd;

        public sp_alta_Direcciones_Clientes(Direcciones_Clientes modelo) : base("sp_alta_Direcciones_Clientes")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Direcciones_Clientes)
        {
            var parametroId = new SqlParameter("@ID_Direcciones_Clientes", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Direcciones_Clientes
                //IN: @ID_Cliente, @Calle, @Altura, @Localidad, @Provincia, @Pais, @Codigo_postal
                parametroId,
                new SqlParameter("@ID_Cliente", (object?)modelo_a_cargar_en_bd.ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Calle", (object?)modelo_a_cargar_en_bd.Calle ?? DBNull.Value),
                new SqlParameter("@Altura", (object?)modelo_a_cargar_en_bd.Altura ?? DBNull.Value),
                new SqlParameter("@Localidad", (object?)modelo_a_cargar_en_bd.Localidad ?? DBNull.Value),
                new SqlParameter("@Provincia", (object?)modelo_a_cargar_en_bd.Provincia ?? DBNull.Value),
                new SqlParameter("@Pais", (object?)modelo_a_cargar_en_bd.Pais ?? DBNull.Value),
                new SqlParameter("@Codigo_postal", (object?)modelo_a_cargar_en_bd.Codigo_postal ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Direcciones_Clientes = (int)parametroId.Value;
        }
    }
}
