using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Contactos_Clientes
    {
        public void Alta(Contactos_Clientes contacto)
        {
            ValidarOLanzar(contacto);
            new sp_alta_Contactos_Clientes(contacto).EjecutarAlta();
        }

        public void Modificacion(Contactos_Clientes contacto)
        {
            ValidarOLanzar(contacto);
            new sp_modificacion_Contactos_Clientes(contacto).EjecutarModificacion();
        }

        public void Baja(int ID_Contactos_Clientes)
        {
            new sp_baja_Contactos_Clientes(ID_Contactos_Clientes).EjecutarBaja();
        }

        public DataTable Listar()
        {
            //HACK: En realidad ni tiene @Activo XD
            bool solo_activos = false;
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            if (solo_activos == true)
            {
                List<SqlParameter> parametros = new List<SqlParameter>
                {
                    new SqlParameter("@Activo", 1)
                };

                return new sp_listar_Contactos_Clientes().EjecutarListado(ref parametros);
            }
            else
            {
                return new sp_listar_Contactos_Clientes().EjecutarListado();
            }
        }

        public DataTable Listar(int ID_Cliente)
        {

            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos. Relacionados a un ID_Cliente
            /// </summary>
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Cliente", ID_Cliente)
            };

            return new sp_listar_Contactos_Clientes().EjecutarListado(ref parametros);
        }

        public Contactos_Clientes ObtenerPorId(int ID_Contactos_Clientes)
        {
            DataTable resultado = new sp_obtener_Contactos_Clientes_por_id().EjecutarObtencion(ID_Contactos_Clientes);
            DataRow fila = resultado.Rows[0];
            Contactos_Clientes contacto = new();
            contacto.ConstruirDesdeDataRow(fila);

            return contacto;
        }

        private static void ValidarOLanzar(Contactos_Clientes contacto)
        {
            if (!ValidadorEntidades.EsValida(contacto, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
