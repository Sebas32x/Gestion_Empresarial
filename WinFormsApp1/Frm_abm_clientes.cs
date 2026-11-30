using Entidades.Modelos;
using logica;
using logica.operaciones;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.DirectoryServices;
using System.Runtime.CompilerServices;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        #region Variables de estado y listas de datos

        // Estado del proceso de alta de un nuevo cliente (null = proceso no iniciado)
        private bool? nc_cliente_cargado = null;
        private bool? nc_direccion_cargada = null;
        private bool? nc_contacto_cargado = null;

        private DataTable lista_clientes = new();
        private DataTable lista_direcciones = new();
        private DataTable lista_contactos = new();

        private DataTable lista_notas_credito = new();
        private DataTable lista_notas_credito_detalles = new();
        private DataTable lista_facturas = new();

        public List<Detalle_Notas_Credito_Clientes> lineas_para_notas_credito = new();
        public List<Detalle_Notas_Credito_Clientes> productos_en_factura = new();

        public Notas_Credito_Clientes construccion_nota_de_credito = new();
        public Detalle_Notas_Credito_Clientes construccion_detalle_nota = new();


        #endregion

        #region Constructor y carga inicial

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cargarCmbClientes();
        }

        //private void cargarDtgNotasDeCredito()
        //{
        //    operaciones_Notas_De_Credito oper = new();
        //    dtg_notas_de_credito.DataSource = oper.Listar(ID_Cliente: (int)ObtenerIdClienteSeleccionado());
        //}

        private void cargarCmbClientes()
        {
            operaciones_Clientes oper = new();
            lista_clientes = oper.Listar();
            cmb_in_lista_de_clientes.DataSource = lista_clientes;
            cmb_in_lista_de_clientes.DisplayMember = "Nombre";
            cmb_in_lista_de_clientes.ValueMember = "ID_Cliente";
        }

        #endregion

        #region Timer del proceso de alta de nuevo cliente

        private void timer_proceso_nuevo_cliente_Tick(object sender, EventArgs e)
        {
            //Mediante condicionales y unas "flags" comprobamos que el usuario haya cargado cada sección
            // para el alta de un nuevo cliente
            //comprobarEtapaDeCargaNuevoCliente();
        }

        private void comprobarEtapaDeCargaNuevoCliente()
        {
            //if (nc_cliente_cargado == true && nc_direccion_cargada == false && nc_contacto_cargado == false)
            //{
            //    // Se marca la sección de cliente en verde y se inhabilita para que no se modifique
            //    grp_contenedor_cliente.BackColor = Color.FromArgb(29, 59, 31);
            //    grp_contenedor_cliente.Enabled = false;

            //    // Se señaliza el siguiente apartado y se habilita para cargar la dirección
            //    grp_contenedor_direccion.BackColor = Color.FromArgb(29, 29, 31);
            //    grp_contenedor_direccion.Enabled = true;
            //}

            //if (nc_cliente_cargado == true && nc_direccion_cargada == true && nc_contacto_cargado == false)
            //{
            //    // Se marca la sección de dirección en verde y se inhabilita
            //    grp_contenedor_direccion.BackColor = Color.FromArgb(29, 59, 31);
            //    grp_contenedor_direccion.Enabled = false;

            //    // Se señaliza el siguiente apartado para continuar con el registro
            //    grp_contenedor_contacto.BackColor = Color.FromArgb(29, 29, 31);
            //    grp_contenedor_contacto.Enabled = true;
            //}

            //if (nc_cliente_cargado == true && nc_direccion_cargada == true && nc_contacto_cargado == true)
            //{
            //    grp_contenedor_contacto.BackColor = Color.FromArgb(29, 59, 31);
            //    grp_contenedor_contacto.Enabled = false;

            //    //CapaDatos.Procedure.ALta
            //    //(
            //    //  txt_in_nombre
            //    //)
            //}
        }

        #endregion

        #region Checkboxes de sección y de estado

        private void chc_in_seccion_cliente_CheckedChanged(object sender, EventArgs e)
        {
            // Habilita la sección baja/modificación de un cliente
            grp_contenedor_cliente.Enabled = chc_in_seccion_cliente.Checked;
        }

        private void chc_in_seccion_direcciones_CheckedChanged(object sender, EventArgs e)
        {
            // Habilita la sección baja/modificación/alta de direcciones
            if (chc_in_seccion_direcciones.Checked == true)
            {
                grp_contenedor_direccion.Enabled = true;
                cargarCmbDirecciones();
            }
            else
            {
                grp_contenedor_direccion.Enabled = false;
            }
        }

        private void chc_in_seccion_contactos_CheckedChanged(object sender, EventArgs e)
        {
            // Habilita la sección baja/modificación/alta de contactos
            if (chc_in_seccion_contactos.Checked == true)
            {
                grp_contenedor_contacto.Enabled = true;
                cargarCmbContactos();
            }
            else
            {
                grp_contenedor_contacto.Enabled = false;
            }
        }

        private void chc_in_cliente_activo_CheckedChanged(object sender, EventArgs e)
        {
            switch (chc_in_cliente_activo.Checked)
            {
                case true:
                    chc_in_cliente_activo.Text = "Activo";
                    break;
                case false:
                    chc_in_cliente_activo.Text = "Inactivo";
                    break;
            }
        }

        #endregion

        #region Radio buttons de modo (nuevo / modificar)

        private void rdb_in_nuevo_cliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_in_nuevo_cliente.Checked == true)
            {
                cmb_in_lista_de_clientes.SelectedItem = null;

                txt_in_cliente_descuento_general.Clear();
                txt_in_cliente_dni_cuit.Clear();
                txt_in_cliente_limite_de_credito.Clear();
                txt_in_cliente_nombre.Clear();
                txt_in_cliente_razon_social.Clear();
                chc_in_cliente_activo.Checked = true;

                chc_in_cliente_activo.Checked = true;

                grp_contenedor_cliente.Enabled = true;
                btn_cliente_guardar.Enabled = true;
                btn_ciente_modificar.Enabled = false;
                btn_cliente_baja.Enabled = false;
            }
            else
            {
                grp_contenedor_cliente.Enabled = false;
                btn_cliente_guardar.Enabled = false;
                btn_ciente_modificar.Enabled = true;
                btn_cliente_baja.Enabled = true;
            }
        }

        private void rdb_in_nueva_direccion_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_in_nueva_direccion.Checked == true)
            {
                cmb_in_direcciones_guardadas.SelectedItem = null;
                cmb_in_direcciones_guardadas.Enabled = false;

                btn_direccion_eliminar.Enabled = false;

                limpiarGroupboxDireccion();
            }
            else
            {
                cmb_in_direcciones_guardadas.Enabled = true;

                btn_direccion_eliminar.Enabled = true;
            }
        }

        private void rdb_in_modificar_direccion_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_in_modificar_direccion.Checked == true)
            {
                cmb_in_direcciones_guardadas.SelectedItem = null;
                cmb_in_direcciones_guardadas.Enabled = true;

                btn_direccion_eliminar.Enabled = true;
            }
            else
            {
                cmb_in_direcciones_guardadas.Enabled = false;

                btn_direccion_eliminar.Enabled = false;
            }
        }

        private void rdb_in_nuevo_contacto_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_in_nuevo_contacto.Checked == true)
            {
                cmb_in_contactos_guardados.SelectedItem = null;
                cmb_in_contactos_guardados.Enabled = false;

                btn_contacto_eliminar.Enabled = false;

                limpiarGroupboxContacto();
            }
            else
            {
                cmb_in_contactos_guardados.Enabled = true;

                btn_contacto_eliminar.Enabled = true;
            }
        }

        private void rdb_in_modificar_contacto_CheckedChanged(object sender, EventArgs e)
        {
            if (rdb_in_modificar_contacto.Checked == true)
            {
                cmb_in_contactos_guardados.SelectedItem = null;
                cmb_in_contactos_guardados.Enabled = true;

                btn_contacto_eliminar.Enabled = true;
            }
            else
            {
                cmb_in_contactos_guardados.Enabled = false;

                btn_contacto_eliminar.Enabled = false;
            }
        }

        #endregion

        #region Botones de guardar / eliminar

        private void btn_cliente_guardar_Click(object sender, EventArgs e)
        {
            try
            {
                //if (nc_cliente_cargado == null || nc_contacto_cargado == null || nc_direccion_cargada == null)
                //{
                //    Entidades.Modelos.Clientes cliente = ObtenerClienteDelFormulario();
                //    new logica.operaciones.operaciones_Clientes().Alta(cliente);
                //}
                //else
                //{
                Entidades.Modelos.Clientes cliente = ObtenerClienteDelFormulario();

                new logica.operaciones.operaciones_Clientes().Alta(cliente);

                nc_cliente_cargado = true;
                limpiarGroupboxCliente();
                cargarCmbClientes();
                MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //TODO: OBTENER ENTIDADES VALIDAS DEL FORMULARIO PARA PODER RETENERLAS LISTAS PARA CARGAR EN LA BASE DE DATOS
        private void btn_direccion_guardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (rdb_in_nueva_direccion.Checked == true)
                {
                    Direcciones_Clientes direccion = ObtenerDireccionClienteDelFormulario();
                    new operaciones_Direcciones_Clientes().Alta(direccion);
                    cargarCmbDirecciones();
                    limpiarGroupboxDireccion();
                    MessageBox.Show(
                        "La operacion se realizo correctamente",
                        "Operación exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    nc_direccion_cargada = true;
                }
                else if (rdb_in_modificar_direccion.Checked == true)
                {

                    //if (cmb_in_direcciones_guardadas.SelectedValue != null && (txt_in_direcion_calle.Text.Length > 1 || txt_in_direccion_localidad.Text.Length > 1 || txt_in_direccion_altura.Text.Length > 1))
                    //{
                    //    Direcciones_Clientes valores_del_formulario = ObtenerDireccionClienteDelFormulario();

                    //    valores_del_formulario.ID_Cliente = (int)ObtenerIdDireccionSeleccionada();
                    //    new operaciones_Direcciones_Clientes().Modificacion(valores_del_formulario);
                    //}
                    //else
                    //{
                    //}
                    Direcciones_Clientes valores_del_formulario = ObtenerDireccionClienteDelFormulario();

                    valores_del_formulario.ID_Direcciones_Clientes = (int)ObtenerIdDireccionSeleccionada();
                    new operaciones_Direcciones_Clientes().Modificacion(valores_del_formulario);

                    limpiarGroupboxDireccion();
                    MessageBox.Show(
                        "La operacion se realizo correctamente",
                        "Operación exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_contacto_guardar_Click(object sender, EventArgs e)
        {
            if (rdb_in_nuevo_contacto.Checked == true)
            {
                Entidades.Modelos.Contactos_Clientes contacto = ObtenerContactoClienteDelFormulario();
                new logica.operaciones.operaciones_Contactos_Clientes().Alta(contacto);

                nc_contacto_cargado = true;
            }
        }

        private void btn_direccion_eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                operaciones_Direcciones_Clientes oper = new();

                oper.Baja((int)ObtenerIdDireccionSeleccionada());
                cargarCmbDirecciones();
                limpiarTodosLosGroupbox();

                MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_contacto_eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                operaciones_Contactos_Clientes oper = new();

                oper.Baja((int)ObtenerIdContactoSeleccionado());
                cargarCmbContactos();
                limpiarTodosLosGroupbox();

                MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_cliente_baja_Click(object sender, EventArgs e)
        {
            try
            {
                operaciones_Clientes oper = new();

                oper.Baja((int)ObtenerIdClienteSeleccionado());
                cargarCmbClientes();
                limpiarTodosLosGroupbox();

                MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Selección en listas desplegables

        private void cmb_in_lista_de_clientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdb_in_nuevo_cliente.Checked == false && cmb_in_lista_de_clientes.SelectedValue is int)
            {
                limpiarTodosLosGroupbox();
                lbl_out_cliente_seleccionado.Text = $"Cliente seleccionado: {lista_clientes.Rows[cmb_in_lista_de_clientes.SelectedIndex]["Nombre"]}";

                chc_in_seccion_cliente.Enabled = true;
                chc_in_seccion_contactos.Enabled = true;
                chc_in_seccion_direcciones.Enabled = true;
                chc_in_seccion_nota_de_credito.Enabled = true;

                ponerClienteEnControles();
                cargarCmbContactos();
                cargarCmbDirecciones();
                cargarLosDataGridView();
            }
            else
            {
                cmb_in_lista_de_clientes.SelectedItem = null;

                rdb_in_nuevo_cliente.Checked = false;
                rdb_in_modificar_cliente.Checked = true;

                chc_in_seccion_cliente.Enabled = false;
                chc_in_seccion_contactos.Enabled = false;
                chc_in_seccion_direcciones.Enabled = false;
                chc_in_seccion_nota_de_credito.Enabled = false;
            }
        }

        private void cmb_in_direcciones_guardadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdb_in_nueva_direccion.Checked == false && cmb_in_direcciones_guardadas.SelectedValue is int)
            {
                ponerDireccionEnControles();
            }
            else
            {
                cmb_in_direcciones_guardadas.SelectedItem = null;
            }
        }

        private void cmb_in_contactos_guardados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rdb_in_nuevo_contacto.Checked == false && cmb_in_contactos_guardados.SelectedValue is int)
            {
                ponerContactoEnControles();
            }
            else
            {
                cmb_in_contactos_guardados.SelectedItem = null;
            }
        }

        #endregion

        #region Carga de datos en los controles

        private void cargarCmbDirecciones()
        {
            lista_direcciones = new operaciones_Direcciones_Clientes().Listar(ID_Cliente: (int)ObtenerIdClienteSeleccionado());
            if (lista_direcciones.Rows.Count > 0)
            {
                cmb_in_direcciones_guardadas.DataSource = lista_direcciones;
                cmb_in_direcciones_guardadas.ValueMember = "ID_Direcciones_Clientes";
                cmb_in_direcciones_guardadas.DisplayMember = "Localidad";
            }
            else
            {
                cmb_in_direcciones_guardadas.DataSource = null;
            }
        }

        private void cargarCmbContactos()
        {
            lista_contactos = new operaciones_Contactos_Clientes().Listar(ID_Cliente: (int)ObtenerIdClienteSeleccionado());

            if (lista_contactos.Rows.Count > 0)
            {
                cmb_in_contactos_guardados.DataSource = lista_contactos;
                cmb_in_contactos_guardados.DisplayMember = "Nombre";
                cmb_in_contactos_guardados.ValueMember = "ID_Contactos_Clientes";
            }
            else
            {
                cmb_in_direcciones_guardadas.DataSource = null;
            }
        }

        private void ponerClienteEnControles()
        {
            operaciones_Clientes oper = new operaciones_Clientes();
            Entidades.Modelos.Clientes cliente_seleccionado = oper.ObtenerPorId((int)ObtenerIdClienteSeleccionado());

            txt_in_cliente_nombre.Text = cliente_seleccionado.Nombre ?? string.Empty;
            txt_in_cliente_razon_social.Text = cliente_seleccionado.Razon_social ?? string.Empty;
            txt_in_cliente_dni_cuit.Text = cliente_seleccionado.CUIT_DNI ?? string.Empty;
            txt_in_cliente_limite_de_credito.Text = cliente_seleccionado.Limite_Credito?.ToString() ?? string.Empty;
            txt_in_cliente_descuento_general.Text = cliente_seleccionado.Descuento_general?.ToString() ?? string.Empty;
            chc_in_cliente_activo.Checked = (cliente_seleccionado.Activo ?? false);
        }

        private void ponerDireccionEnControles()
        {
            int? idDireccion = ObtenerIdDireccionSeleccionada();
            if (idDireccion == null)
            {
                throw new Exception("Fallo al cargar la infromacion del cliente en los controles");
            }

            operaciones_Direcciones_Clientes oper = new operaciones_Direcciones_Clientes();
            Entidades.Modelos.Direcciones_Clientes direccion_seleccionada = oper.ObtenerPorId((int)idDireccion);

            txt_in_direcion_calle.Text = direccion_seleccionada.Calle ?? string.Empty;
            txt_in_direccion_altura.Text = direccion_seleccionada.Altura?.ToString() ?? string.Empty;
            txt_in_direccion_localidad.Text = direccion_seleccionada.Localidad ?? string.Empty;
            txt_in_direccion_provincia.Text = direccion_seleccionada.Provincia ?? string.Empty;
            txt_in_direccion_pais.Text = direccion_seleccionada.Pais ?? string.Empty;
            txt_in_direccion_codigo_postal.Text = direccion_seleccionada.Codigo_postal ?? string.Empty;
        }

        private void ponerContactoEnControles()
        {
            int? idContacto = ObtenerIdContactoSeleccionado();
            if (idContacto == null)
            {
                throw new Exception("Fallo al cargar la infromacion del cliente en los controles");
            }

            operaciones_Contactos_Clientes oper = new operaciones_Contactos_Clientes();
            Entidades.Modelos.Contactos_Clientes contacto_seleccionado = oper.ObtenerPorId((int)idContacto);

            txt_in_contacto_nombre.Text = contacto_seleccionado.Nombre ?? string.Empty;
            txt_in_contacto_telefono.Text = contacto_seleccionado.Telefono ?? string.Empty;
            txt_in_contacto_sector.Text = contacto_seleccionado.Sector ?? string.Empty;
            txt_in_contacto_email.Text = contacto_seleccionado.Email ?? string.Empty;
        }

        private void limpiarTodosLosGroupbox()
        {
            limpiarGroupboxCliente();
            limpiarGroupboxContacto();
            limpiarGroupboxDireccion();
        }

        private void limpiarGroupboxNotaDeCredito()
        {
            txt_in_info.Clear();
            ud_in_cantidad.Value = 0;
            dtg_Nota_Credito_lineas.DataSource = null;
        }
        private void limpiarGroupboxCliente()
        {
            txt_in_cliente_nombre.Clear();
            txt_in_cliente_razon_social.Clear();
            txt_in_cliente_dni_cuit.Clear();
            txt_in_cliente_limite_de_credito.Clear();
            txt_in_cliente_descuento_general.Clear();
        }

        private void limpiarGroupboxContacto()
        {
            cmb_in_contactos_guardados.SelectedItem = null;

            txt_in_contacto_nombre.Clear();
            txt_in_contacto_telefono.Clear();
            txt_in_contacto_sector.Clear();
            txt_in_contacto_email.Clear();
        }

        private void limpiarGroupboxDireccion()
        {
            cmb_in_direcciones_guardadas.SelectedItem = null;

            txt_in_direcion_calle.Clear();
            txt_in_direccion_altura.Clear();
            txt_in_direccion_localidad.Clear();
            txt_in_direccion_provincia.Clear();
            txt_in_direccion_pais.Clear();
            txt_in_direccion_codigo_postal.Clear();
        }

        #endregion

        #region Lectura de datos desde los controles

        private Entidades.Modelos.Clientes ObtenerClienteDelFormulario()
        {
            try
            {
                Entidades.Modelos.Clientes entidad = new Entidades.Modelos.Clientes
                {
                    Nombre = txt_in_cliente_nombre.Text.Trim(),
                    Razon_social = TextoONull(txt_in_cliente_razon_social.Text),
                    CUIT_DNI = TextoONull(txt_in_cliente_dni_cuit.Text),
                    Limite_Credito = DecimalONull(txt_in_cliente_limite_de_credito.Text),
                    Descuento_general = DecimalONull(txt_in_cliente_descuento_general.Text),
                    Activo = chc_in_cliente_activo.Checked
                };

                return ValidarEntidad(entidad);
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        private Entidades.Modelos.Direcciones_Clientes ObtenerDireccionClienteDelFormulario()
        {
            try
            {
                Entidades.Modelos.Direcciones_Clientes entidad = new()
                {
                    ID_Cliente = ObtenerIdClienteSeleccionado(),
                    Calle = TextoONull(txt_in_direcion_calle.Text),
                    Altura = IntONull(txt_in_direccion_altura.Text),
                    Localidad = TextoONull(txt_in_direccion_localidad.Text),
                    Provincia = TextoONull(txt_in_direccion_provincia.Text),
                    Pais = TextoONull(txt_in_direccion_pais.Text),
                    Codigo_postal = TextoONull(txt_in_direccion_codigo_postal.Text)
                };

                return ValidarEntidad(entidad);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private Entidades.Modelos.Contactos_Clientes ObtenerContactoClienteDelFormulario()
        {
            try
            {
                Entidades.Modelos.Contactos_Clientes entidad = new()
                {
                    ID_Cliente = ObtenerIdClienteSeleccionado(),
                    Nombre = TextoONull(txt_in_contacto_nombre.Text),
                    Telefono = TextoONull(txt_in_contacto_telefono.Text),
                    Sector = TextoONull(txt_in_contacto_sector.Text),
                    Email = TextoONull(txt_in_contacto_email.Text)
                };

                return ValidarEntidad(entidad);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // Valida cualquier entidad y la devuelve, o lanza excepción con los errores encontrados
        private static T ValidarEntidad<T>(T entidad) where T : class
        {
            //List<string> errores;
            //if (ValidadorEntidades.EsValida(entidad, out errores))
            //{
            //    return entidad;
            //}
            //else
            //{
            //    throw new Exception("La informacion de cliente que ingreso es invalida" +"\n" +"Errores de validación:\n" + string.Join("\n", errores));
            //}
            return entidad;
        }

        private int? ObtenerIdClienteSeleccionado()
        {
            if (cmb_in_lista_de_clientes.SelectedValue == null)
            {
                return null;
            }

            if (cmb_in_lista_de_clientes.SelectedValue is int idCliente)
            {
                return idCliente;
            }

            return Convert.ToInt32(cmb_in_lista_de_clientes.SelectedValue);
        }

        private int? ObtenerIdContactoSeleccionado()
        {
            if (cmb_in_contactos_guardados.SelectedValue == null)
            {
                return null;
            }

            if (cmb_in_contactos_guardados.SelectedValue is int idContacto)
            {
                return idContacto;
            }

            return Convert.ToInt32(cmb_in_contactos_guardados.SelectedValue);
        }

        private int? ObtenerIdDireccionSeleccionada()
        {
            if (cmb_in_direcciones_guardadas.SelectedValue == null)
            {
                return null;
            }

            if (cmb_in_direcciones_guardadas.SelectedValue is int idDireccion)
            {
                return idDireccion;
            }

            return Convert.ToInt32(cmb_in_direcciones_guardadas.SelectedValue);
        }

        #endregion

        #region Conversiones de texto

        private static string? TextoONull(string? texto)
        {
            return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
        }

        private static decimal? DecimalONull(string? texto)
        {
            texto = TextoONull(texto);
            if (texto == null)
            {
                return null;
            }

            return decimal.Parse(texto);
        }

        private static int? IntONull(string? texto)
        {
            texto = TextoONull(texto);
            if (texto == null)
            {
                return null;
            }

            return int.Parse(texto);
        }

        #endregion

        #region Código anterior (no se usa, se conserva como referencia)

        /*viejo procedimiento 'Nuevo Cliente'

        if (rdb_in_nuevo_cliente.Checked == true)
        {
            //Se eligio registrar un nuevo cliente

            nc_cliente_cargado = false;
            nc_direccion_cargada = false;
            nc_contacto_cargado = false;

            timer_proceso_nuevo_cliente.Start();

            btn_cliente_baja.Enabled = false;
            btn_ciente_modificar.Enabled = false;
            btn_cliente_guardar.Enabled = true;

            rdb_in_nueva_direccion.Checked = true;
            rdb_in_modificar_direccion.Checked = false;
            rdb_in_modificar_direccion.Enabled = false;

            rdb_in_nuevo_contacto.Checked = true;
            rdb_in_modificar_contacto.Checked = false;
            rdb_in_modificar_contacto.Enabled = false;

            grp_contenedor_cliente.Enabled = true;
            grp_contenedor_contacto.Enabled = false;
            grp_contenedor_direccion.Enabled = false;

            //Ya que deben de agregarse los datos de contacto y direccion de cada
            //nuevo cliente de forma obligatoria. Pues que el proceso este señalizado
            //y guiado por colores

            grp_contenedor_contacto.BackColor = Color.FromArgb(129, 29, 31);
            grp_contenedor_direccion.BackColor = Color.FromArgb(129, 29, 31);
        }
        else if (rdb_in_nuevo_cliente.Checked == false)
        {
            //Se vuelve al estado default de los groubox que es "enabled = false"
            grp_contenedor_cliente.Enabled = false;
            grp_contenedor_contacto.Enabled = false;
            grp_contenedor_direccion.Enabled = false;

            //tambien pasan a null las flags que guiaban el proceso de alta de un nuevo cliente
            nc_direccion_cargada = null;
            nc_cliente_cargado = null;
            nc_contacto_cargado = null;

            //se vuelven a habilitar los botones que fueron inhabilitados para el proceso controlado
            btn_cliente_baja.Enabled = true;
            btn_ciente_modificar.Enabled = true;
            rdb_in_modificar_direccion.Enabled = true;
            rdb_in_modificar_contacto.Enabled = true;
        }
        */

        #endregion

        private void button2_Click(object sender, EventArgs e)
        {
            limpiarTodosLosGroupbox();
            cmb_in_lista_de_clientes.SelectedItem = null;
        }

        #region voids demasiado VOIDs
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_ciente_modificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmb_in_lista_de_clientes.SelectedValue != null && (txt_in_cliente_nombre.Text.Length > 1 || txt_in_cliente_razon_social.Text.Length > 1))
                {
                    Clientes valores_del_formulario = ObtenerClienteDelFormulario();

                    valores_del_formulario.ID_Cliente = (int)ObtenerIdClienteSeleccionado();
                    new operaciones_Clientes().Modificacion(valores_del_formulario);
                }
                else
                {
                    MessageBox.Show(
                    "No deje al cliente sin la informacion minima",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }


                MessageBox.Show(
                "La operacion se realizo correctamente",
                "Operación exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

                limpiarGroupboxCliente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btn_contacto_guardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (rdb_in_nuevo_contacto.Checked == true)
                {
                    Contactos_Clientes contactos = ObtenerContactoClienteDelFormulario();
                    new operaciones_Contactos_Clientes().Alta(contactos);

                    nc_direccion_cargada = true;
                    cargarCmbContactos();
                    limpiarGroupboxContacto();
                    MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
                else if (rdb_in_modificar_contacto.Checked == true)
                {

                    //if (cmb_in_contactos_guardados.SelectedValue != null && (txt_in_contacto_nombre.Text.Length > 1 || txt_in_contacto_telefono.Text.Length > 1 || txt_in_contacto_email.Text.Length > 1))
                    //{
                    //}
                    //else
                    //{
                    //}
                    Contactos_Clientes valores_del_formulario = ObtenerContactoClienteDelFormulario();

                    valores_del_formulario.ID_Contactos_Clientes = (int)ObtenerIdContactoSeleccionado();
                    new operaciones_Contactos_Clientes().Modificacion(valores_del_formulario);
                    limpiarGroupboxContacto();
                    MessageBox.Show(
                    "La operacion se realizo correctamente",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void rdb_in_modificar_cliente_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rdb_in_nueva_nota_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void lbl_out_cliente_seleccionado_Click(object sender, EventArgs e)
        {

        }

        private void vScrollBar2_Scroll(object sender, ScrollEventArgs e)
        {

        }
        #endregion

        #region Metodos en general

        private void obtenerProductosDeFacturas(int id_factura_seleccionada)
        {
            try
            {
                //cargamos la informacion de productos de la factura unas listas globales
                //siguiente, utilizar esa informacion para cargar lineas validas en los detalles del remito.
                operaciones_Factura ope_f = new();

                DataTable delta = ope_f.ObtenerProductosFacturados(id_factura_seleccionada);
                List<Detalle_Notas_Credito_Clientes> lineas_de_detalles = new();
                foreach (DataRow fila in delta.Rows)
                {
                    Detalle_Notas_Credito_Clientes detalle = new Detalle_Notas_Credito_Clientes();
                    detalle.ConstruirDesdeDataRow(fila);
                    lineas_de_detalles.Add(detalle);
                }
                productos_en_factura = lineas_de_detalles;
                lineas_para_notas_credito = new();

                //foreach (Detalle_Notas_Credito_Clientes linea in lineas_de_detalles)
                //{
                //    // Aquí puedes acceder a las propiedades de cada línea de detalle

                //}
            }
            catch (Exception x)
            {

                MessageBox.Show("Algo salio mal al tratar de recupoerar la lista de productos facturados en esta factura" + x.Message);
            }

        }

        private int ObtenerIndiceProductoEnLista(int id_producto)
        {
            try
            {
                int index = 0;
                foreach (Detalle_Notas_Credito_Clientes delta in productos_en_factura)
                {
                    if (delta.ID_Producto == id_producto)
                    {
                        return index;
                    }
                    else
                    {
                        index++;
                    }
                }
                throw new Exception("Ese producto no estaba incluido en la factura original");
            }
            catch (Exception)
            {

                throw;
            }
        }
        private int ObtenerIdFacturaSeleccionada()
        {

            try
            {
                if (dtg_Facturas_de_ventas.SelectedRows.Count > 0)
                {
                    if (dtg_Facturas_de_ventas.SelectedRows.Count == 1)
                    {
                        int id_factura_seleccionado = (int)dtg_Facturas_de_ventas["ID_Factura", dtg_Facturas_de_ventas.SelectedRows[0].Index].Value;
                        return id_factura_seleccionado;
                    }
                    else
                    {
                        throw new Exception("Debe seleccionar solo una factura");
                    }
                }
                else
                {
                    throw new Exception("Debe seleccionar una factura para crear una nota de credito con ella");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void cargarLosDataGridView()
        {
            lista_facturas.Clear();
            lista_notas_credito.Clear();
            lista_notas_credito_detalles.Clear();

            cargarDataGridViewFacturas();
            cargarDataGridViewNotasDeCredito();
        }

        private void cargarDataGridViewDetalleFacturas()
        {
            if (ObtenerIdFacturaSeleccionada() > 0)
            {
                dtg_factura_detalles.DataSource = new logica.operaciones.operaciones_Detalle_Factura().Listar(ObtenerIdFacturaSeleccionada());
            }
            else
            {
                dtg_factura_detalles.DataSource = null;
            }
        }
        private void cargarDataGridViewFacturas()
        {
            if (ObtenerIdClienteSeleccionado() != null)
            {
                lista_facturas = new logica.operaciones.operaciones_Factura().Listar((int)ObtenerIdClienteSeleccionado());
                if (lista_facturas.Rows.Count > 0)
                {
                    dtg_Facturas_de_ventas.DataSource = lista_facturas;
                    cargarDataGridViewDetalleFacturas();
                }
                else lista_facturas = new();
            }
            else
            {
                dtg_Facturas_de_ventas.DataSource = null;
            }
        }
        private void cargarDataGridViewNotasDeCredito()
        {
            if (ObtenerIdClienteSeleccionado() != null)
            {
                lista_notas_credito = new logica.operaciones.operaciones_Notas_Credito_Clientes().Listar((int)ObtenerIdClienteSeleccionado());
                if (lista_notas_credito.Rows.Count > 0)
                {
                    dtg_Nota_Credito.DataSource = lista_notas_credito;
                    cargarDataGridViewNotasDeCreditoDetalles();
                }
                else lista_notas_credito = new();
            }
            else
            {
                dtg_Nota_Credito.DataSource = null;
            }
        }
        private int ObtenerIdNotaCreditoSeleccionada()
        {
            if (dtg_Nota_Credito.Rows.Count > 0)
            {
                return (int)dtg_Nota_Credito["ID_Nota_Credito_Clientes", dtg_Nota_Credito.SelectedRows[0].Index].Value;
            }
            else
            {

                throw new Exception("No hay ninguna nota de credito seleccionada");
            }
        }
        private void cargarDataGridViewNotasDeCreditoDetalles()
        {
            //Solo ejecutar tras la cargar el dtgv de notas de credito (entidad fuerte)
            if (true)
            {
                int id_seleccionado = ObtenerIdNotaCreditoSeleccionada();


                lista_notas_credito_detalles = new logica.operaciones.operaciones_Detalle_Notas_Credito_Clientes().Listar(id_seleccionado);
                if (lista_notas_credito_detalles.Rows.Count > 0)
                {
                    //MessageBox.Show("Dtg nc lineas CARGADO");
                    dtg_Nota_Credito_lineas.DataSource = lista_notas_credito_detalles;
                    dtg_Nota_Credito_lineas.Columns["ID_Detalle_Notas_Credito_Clientes"].Visible = false;
                }
                else
                {
                    lista_notas_credito_detalles = new();
                    dtg_Nota_Credito_lineas.Rows.Clear();
                }
            }
            else
            {
                dtg_Nota_Credito_lineas.DataSource = null;
            }
        }


        #endregion

        private void dtg_Nota_Credito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                operaciones_Notas_Credito_Clientes opNotasC = new();

                opNotasC.Baja(ObtenerIdNotaCreditoSeleccionada());
                MessageBox.Show("Operacion exitosa (^^)");
                limpiarGroupboxNotaDeCredito();
                cargarDataGridViewNotasDeCredito();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error durante la operacion", ex.Message);
            }
        }

        private void cmb_in_producto_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_in_info.Clear();
            ud_in_cantidad.Value = 0;

        }

        private void prepararLineasNotasDeCredito()
        {
            try
            {
                int id_factura_seleccionada = construccion_nota_de_credito.ID_Factura;
                obtenerProductosDeFacturas(id_factura_seleccionada);
                cmb_in_producto.DataSource = new operaciones_Factura().ObtenerProductosFacturados(id_factura_seleccionada);
                cmb_in_producto.DisplayMember = "Nombre";
                cmb_in_producto.ValueMember = "ID_Producto";
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void guardarEntidadDetalleNotaCreditoDesdeFormulario()
        {
            try
            {
                foreach (Detalle_Notas_Credito_Clientes producto_og in productos_en_factura.ToArray())
                {
                    if (producto_og.ID_Producto == (int)cmb_in_producto.SelectedValue)
                    {
                        if (ud_in_cantidad.Value > producto_og.Cantidad)
                        {
                            throw new Exception("La cantidad no puede excederse de la cantidad facturada");
                        }

                        Detalle_Notas_Credito_Clientes delta = new()
                        {
                            ID_Producto = producto_og.ID_Producto,
                            Cantidad = ud_in_cantidad.Value,
                            Unidad = producto_og.Unidad,
                            Info = TextoONull(txt_in_info.Text),
                            Precio_unitario = producto_og.Precio_unitario
                        };

                        lineas_para_notas_credito.Add(delta);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            throw new Exception("No se encontró el producto seleccionado en la lista de productos de la factura");
        }
        private void btn_Notas_nueva_Click(object sender, EventArgs e)
        {

            try
            {
                int id_factura_seleccionada = ObtenerIdFacturaSeleccionada();
                construccion_nota_de_credito.ID_Factura = id_factura_seleccionada;
                construccion_nota_de_credito.ID_Cliente = (int)ObtenerIdClienteSeleccionado();
                construccion_nota_de_credito.Activo = true;
                construccion_nota_de_credito.Fecha = DateTime.Now;

                dtg_Nota_Credito.DataSource = lista_notas_credito;

                grp_contenedor_lineas_nc.Enabled = true;
                btn_Notas_eliminar.Enabled = false;
                dtg_Nota_Credito.DataSource = new List<Notas_Credito_Clientes>() { construccion_nota_de_credito };
                dtg_Nota_Credito.Columns["ID_Nota_Credito_Clientes"].Visible = false;

                dtg_Nota_Credito_lineas.DataSource = null;

                prepararLineasNotasDeCredito();

            }
            catch (Exception x)
            {

                MessageBox.Show(x.Message);
            }



        }

        private void groupBox1_Enter_2(object sender, EventArgs e)
        {

        }

        private void btn_Notas_añadir_linea_Click(object sender, EventArgs e)
        {
            try
            {
                guardarEntidadDetalleNotaCreditoDesdeFormulario();
                if (lineas_para_notas_credito.Count > 0)
                {
                    dtg_Nota_Credito_lineas.DataSource = null;
                    dtg_Nota_Credito_lineas.DataSource = lineas_para_notas_credito;
                    dtg_Nota_Credito_lineas.Columns["ID_Detalle_Notas_Credito_Clientes"].Visible = false;
                    dtg_Nota_Credito_lineas.Columns["ID_Nota_Credito_Clientes"].Visible = false;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error durante la operacion");

            }
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string delta = $"dtg_nc ds: {dtg_Nota_Credito.DataSource.ToString()}  | filas: {dtg_Nota_Credito.Rows.Count}";
            dtg_Facturas_de_ventas.Enabled = false;
            dtg_Nota_Credito.Enabled = true;

            MessageBox.Show(delta, $"Stop, look  behind");
            dtg_Facturas_de_ventas.Enabled = true;
            dtg_Nota_Credito.Enabled = false;

            string epsilon = "";

            foreach (Detalle_Notas_Credito_Clientes nashe in lineas_para_notas_credito)
            {
                epsilon += "\n ";
                epsilon += $"{nashe.ID_Producto.ToString()} | ";
                epsilon += $"{nashe.Cantidad.ToString()} | ";
                epsilon += $"{nashe.Info.ToString()} | ";
                epsilon += $"{nashe.Precio_unitario.ToString()} | ";
                epsilon += "\n ";
            }


            MessageBox.Show(epsilon);
        }

        private void btn_Notas_guardar_Click(object sender, EventArgs e)
        {
            try
            {
                operaciones_Detalle_Notas_Credito_Clientes opDetallesNC = new();
                operaciones_Notas_Credito_Clientes opNotasC = new();

                int id_nota_credito_resultante;
                opNotasC.Alta(construccion_nota_de_credito, out id_nota_credito_resultante);

                foreach (Detalle_Notas_Credito_Clientes linea in lineas_para_notas_credito)
                {
                    linea.ID_Nota_Credito_Clientes = id_nota_credito_resultante;
                    opDetallesNC.Alta(linea);
                }

                MessageBox.Show("Nota de credito cargada con exito ¡Succes!");
                dtg_Nota_Credito.DataSource = null;
                dtg_Nota_Credito_lineas.DataSource = null;
                cargarLosDataGridView();
                grp_contenedor_lineas_nc.Enabled = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error durante la operacion");
            }


        }

        private void dtg_Nota_Credito_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cargarDataGridViewNotasDeCreditoDetalles();
        }

        private void dtg_Facturas_de_ventas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cargarDataGridViewDetalleFacturas();
        }

        private void btn_Notas_eliminar_linea_Click(object sender, EventArgs e)
        {
            if (dtg_Nota_Credito_lineas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una línea para eliminar.", "Aviso");
                return;
            }

            DataGridViewRow filaSeleccionada = dtg_Nota_Credito_lineas.SelectedRows[0];

            if (filaSeleccionada.IsNewRow)
            {
                return;
            }

            if (filaSeleccionada.DataBoundItem is Detalle_Notas_Credito_Clientes lineaSeleccionada)
            {
                lineas_para_notas_credito.Remove(lineaSeleccionada);

                dtg_Nota_Credito_lineas.DataSource = null;
                dtg_Nota_Credito_lineas.DataSource = lineas_para_notas_credito;

                if (dtg_Nota_Credito_lineas.Columns.Contains("ID_Detalle_Notas_Credito_Clientes"))
                {
                    dtg_Nota_Credito_lineas.Columns["ID_Detalle_Notas_Credito_Clientes"].Visible = false;
                }

                if (dtg_Nota_Credito_lineas.Columns.Contains("ID_Nota_Credito_Clientes"))
                {
                    dtg_Nota_Credito_lineas.Columns["ID_Nota_Credito_Clientes"].Visible = false;
                }
            }
        }

        private void chc_in_seccion_nota_de_credito_CheckedChanged(object sender, EventArgs e)
        {
            grp_contenedor_nota_de_credito.Enabled= (bool)chc_in_seccion_nota_de_credito.Checked;
        }
    }
}
