using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Direcciones_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Direcciones_Clientes modelo_a_modificar_en_bd;

        public sp_modificacion_Direcciones_Clientes(Direcciones_Clientes modelo) : base("sp_modificacion_Direcciones_Clientes")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Direcciones_Clientes, @ID_Cliente, @Calle, @Altura, @Localidad, @Provincia, @Pais, @Codigo_postal
                new SqlParameter("@ID_Direcciones_Clientes", modelo_a_modificar_en_bd.ID_Direcciones_Clientes),
                new SqlParameter("@ID_Cliente", (object?)modelo_a_modificar_en_bd.ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Calle", (object?)modelo_a_modificar_en_bd.Calle ?? DBNull.Value),
                new SqlParameter("@Altura", (object?)modelo_a_modificar_en_bd.Altura ?? DBNull.Value),
                new SqlParameter("@Localidad", (object?)modelo_a_modificar_en_bd.Localidad ?? DBNull.Value),
                new SqlParameter("@Provincia", (object?)modelo_a_modificar_en_bd.Provincia ?? DBNull.Value),
                new SqlParameter("@Pais", (object?)modelo_a_modificar_en_bd.Pais ?? DBNull.Value),
                new SqlParameter("@Codigo_postal", (object?)modelo_a_modificar_en_bd.Codigo_postal ?? DBNull.Value)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}


//TODO: CORRECTA MODIFICACION DE DIRECCIONES CLIENTES