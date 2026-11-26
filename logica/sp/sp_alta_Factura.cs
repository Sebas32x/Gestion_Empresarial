using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Factura : Datos.ejecutorStoredProcedure
    {
        private Factura modelo_a_cargar_en_bd;

        public sp_alta_Factura(Factura modelo) : base("sp_alta_Factura")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Factura)
        {
            ///Sale el paramtro de salida ID_Factura
            var parametroId = new SqlParameter("@ID_Factura", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Factura
                //IN: @ID_Cliente, @campo_adicional, @Fecha
                parametroId,
                new SqlParameter("@ID_Cliente", modelo_a_cargar_en_bd.ID_Cliente),
                new SqlParameter("@campo_adicional", (object?)modelo_a_cargar_en_bd.campo_adicional ?? "RELLENO"),
                new SqlParameter("@Fecha", modelo_a_cargar_en_bd.Fecha)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Factura = (int)parametroId.Value;
        }
    }
}
