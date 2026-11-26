using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;

namespace logica.operaciones
{
    public class operaciones_Clientes
    {
        public void Alta(Clientes cliente)
        {
            ValidarOLanzar(cliente);
            new sp_alta_Clientes(cliente).EjecutarAlta();
        }

        public void Modificacion(Clientes cliente)
        {
            ValidarOLanzar(cliente);
            new sp_modificacion_Clientes(cliente).EjecutarModificacion();
        }

        public void Baja(int ID_Cliente)
        {
            new sp_baja_Clientes(ID_Cliente).EjecutarBaja();
        }

        public DataTable Listar(bool solo_activos = true)
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            if (solo_activos == true)
            {
                List<SqlParameter> parametros = new List<SqlParameter>
                {
                    new SqlParameter("@Activo", 1)
                };

                return new sp_listar_Clientes().EjecutarListado(ref parametros);
            }
            else
            {
                return new sp_listar_Clientes().EjecutarListado();
            }
        }
        public Clientes ObtenerPorId(int ID_Cliente)
        {
            DataTable resultado = new sp_obtener_Clientes_por_id().EjecutarObtencion(ID_Cliente);
            DataRow fila = resultado.Rows[0];
            Clientes cliente = new();
            cliente.ConstruirDesdeDataRow(fila);

            return cliente;
        }

        private static void ValidarOLanzar(Clientes cliente)
        {
            if (!ValidadorEntidades.EsValida(cliente, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
