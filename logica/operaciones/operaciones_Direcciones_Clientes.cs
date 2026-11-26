using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Direcciones_Clientes
    {
        public void Alta(Direcciones_Clientes direccion)
        {
            ValidarOLanzar(direccion);
            new sp_alta_Direcciones_Clientes(direccion).EjecutarAlta();
        }

        public void Modificacion(Direcciones_Clientes direccion)
        {
            ValidarOLanzar(direccion);
            new sp_modificacion_Direcciones_Clientes(direccion).EjecutarModificacion();
        }

        public void Baja(int ID_Direcciones_Clientes)
        {
            new sp_baja_Direcciones_Clientes(ID_Direcciones_Clientes).EjecutarBaja();
        }

        public DataTable Listar()
        {
            //HACK: En realidad ni tiene @Activo XD
            bool solo_activos = false;
            
            if (solo_activos == true)
            {
                List<SqlParameter> parametros = new List<SqlParameter>
                {
                    new SqlParameter("@Activo", 1)
                };

                return new sp_listar_Direcciones_Clientes().EjecutarListado(ref parametros);
            }
            else
            {
                return new sp_listar_Direcciones_Clientes().EjecutarListado();
            }
        }
        public DataTable Listar(int ID_Cliente)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Cliente", ID_Cliente)
            };

            return new sp_listar_Direcciones_Clientes().EjecutarListado(ref parametros);
        }

        public Direcciones_Clientes ObtenerPorId(int ID_Direcciones_Clientes)
        {
            DataTable resultado = new sp_obtener_Direcciones_Clientes_por_id().EjecutarObtencion(ID_Direcciones_Clientes);
            DataRow fila = resultado.Rows[0];
            Direcciones_Clientes direccion = new();
            direccion.ConstruirDesdeDataRow(fila);

            return direccion;
        }

        private static void ValidarOLanzar(Direcciones_Clientes direccion)
        {
            if (!ValidadorEntidades.EsValida(direccion, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
