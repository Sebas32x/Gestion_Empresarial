using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Notas_Credito_Clientes modelo_a_modificar_en_bd;

        public sp_modificacion_Notas_Credito_Clientes(Notas_Credito_Clientes modelo) : base("sp_modificacion_Notas_Credito_Clientes")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Nota_Credito_Clientes, @ID_Factura, @ID_Cliente, @Fecha, @Activo
                new SqlParameter("@ID_Nota_Credito_Clientes", modelo_a_modificar_en_bd.ID_Nota_Credito_Clientes),
                new SqlParameter("@ID_Factura", modelo_a_modificar_en_bd.ID_Factura),
                new SqlParameter("@ID_Cliente", modelo_a_modificar_en_bd.ID_Cliente),
                new SqlParameter("@Fecha", modelo_a_modificar_en_bd.Fecha),
                new SqlParameter("@Activo", modelo_a_modificar_en_bd.Activo)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
