namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            txt_in_direccion_pais = new TextBox();
            txt_in_direcion_calle = new TextBox();
            txt_in_direccion_altura = new TextBox();
            txt_in_direccion_localidad = new TextBox();
            btn_cliente_guardar = new Button();
            btn_cliente_baja = new Button();
            btn_ciente_modificar = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txt_in_direccion_provincia = new TextBox();
            txt_in_direccion_codigo_postal = new TextBox();
            txt_in_contacto_nombre = new TextBox();
            txt_in_contacto_telefono = new TextBox();
            txt_in_contacto_sector = new TextBox();
            txt_in_contacto_email = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label6 = new Label();
            label7 = new Label();
            txt_in_cliente_nombre = new TextBox();
            txt_in_cliente_razon_social = new TextBox();
            txt_in_cliente_dni_cuit = new TextBox();
            txt_in_cliente_limite_de_credito = new TextBox();
            txt_in_cliente_descuento_general = new TextBox();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            chc_in_cliente_activo = new CheckBox();
            grp_contenedor_cliente = new GroupBox();
            grp_contenedor_direccion = new GroupBox();
            rdb_in_modificar_direccion = new RadioButton();
            btn_direccion_eliminar = new Button();
            btn_direccion_guardar = new Button();
            rdb_in_nueva_direccion = new RadioButton();
            cmb_in_direcciones_guardadas = new ComboBox();
            grp_contenedor_contacto = new GroupBox();
            rdb_in_modificar_contacto = new RadioButton();
            btn_contacto_eliminar = new Button();
            btn_contacto_guardar = new Button();
            rdb_in_nuevo_contacto = new RadioButton();
            cmb_in_contactos_guardados = new ComboBox();
            groupBox3 = new GroupBox();
            lbl_out_cliente_seleccionado = new Label();
            button2 = new Button();
            button1 = new Button();
            chc_in_seccion_nota_de_credito = new CheckBox();
            rdb_in_modificar_cliente = new RadioButton();
            rdb_in_nuevo_cliente = new RadioButton();
            label20 = new Label();
            cmb_in_lista_de_clientes = new ComboBox();
            label18 = new Label();
            chc_in_seccion_contactos = new CheckBox();
            chc_in_seccion_direcciones = new CheckBox();
            chc_in_seccion_cliente = new CheckBox();
            timer_proceso_nuevo_cliente = new System.Windows.Forms.Timer(components);
            grp_contenedor_nota_de_credito = new GroupBox();
            label17 = new Label();
            panel1 = new Panel();
            label21 = new Label();
            button3 = new Button();
            dtg_Facturas_de_ventas = new DataGridView();
            dtg_Nota_Credito = new DataGridView();
            dtg_factura_detalles = new DataGridView();
            btn_Notas_guardar = new Button();
            btn_Notas_eliminar = new Button();
            btn_Notas_nueva = new Button();
            grp_contenedor_lineas_nc = new GroupBox();
            label19 = new Label();
            dtg_Nota_Credito_lineas = new DataGridView();
            ud_in_cantidad = new NumericUpDown();
            cmb_in_producto = new ComboBox();
            btn_Notas_eliminar_linea = new Button();
            btn_Notas_añadir_linea = new Button();
            txt_in_info = new TextBox();
            splistarNotasCreditoClientesBindingSource = new BindingSource(components);
            timer1 = new System.Windows.Forms.Timer(components);
            grp_contenedor_cliente.SuspendLayout();
            grp_contenedor_direccion.SuspendLayout();
            grp_contenedor_contacto.SuspendLayout();
            groupBox3.SuspendLayout();
            grp_contenedor_nota_de_credito.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtg_Facturas_de_ventas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtg_Nota_Credito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtg_factura_detalles).BeginInit();
            grp_contenedor_lineas_nc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtg_Nota_Credito_lineas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ud_in_cantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splistarNotasCreditoClientesBindingSource).BeginInit();
            SuspendLayout();
            // 
            // txt_in_direccion_pais
            // 
            txt_in_direccion_pais.BackColor = SystemColors.ControlLight;
            txt_in_direccion_pais.ForeColor = SystemColors.ControlText;
            txt_in_direccion_pais.Location = new Point(137, 179);
            txt_in_direccion_pais.Name = "txt_in_direccion_pais";
            txt_in_direccion_pais.Size = new Size(119, 23);
            txt_in_direccion_pais.TabIndex = 21;
            // 
            // txt_in_direcion_calle
            // 
            txt_in_direcion_calle.BackColor = SystemColors.ControlLight;
            txt_in_direcion_calle.ForeColor = SystemColors.ControlText;
            txt_in_direcion_calle.Location = new Point(12, 125);
            txt_in_direcion_calle.Name = "txt_in_direcion_calle";
            txt_in_direcion_calle.Size = new Size(119, 23);
            txt_in_direcion_calle.TabIndex = 2;
            // 
            // txt_in_direccion_altura
            // 
            txt_in_direccion_altura.BackColor = SystemColors.ControlLight;
            txt_in_direccion_altura.ForeColor = SystemColors.ControlText;
            txt_in_direccion_altura.Location = new Point(137, 125);
            txt_in_direccion_altura.Name = "txt_in_direccion_altura";
            txt_in_direccion_altura.Size = new Size(119, 23);
            txt_in_direccion_altura.TabIndex = 4;
            // 
            // txt_in_direccion_localidad
            // 
            txt_in_direccion_localidad.BackColor = SystemColors.ControlLight;
            txt_in_direccion_localidad.ForeColor = SystemColors.ControlText;
            txt_in_direccion_localidad.Location = new Point(262, 125);
            txt_in_direccion_localidad.Name = "txt_in_direccion_localidad";
            txt_in_direccion_localidad.Size = new Size(119, 23);
            txt_in_direccion_localidad.TabIndex = 5;
            // 
            // btn_cliente_guardar
            // 
            btn_cliente_guardar.BackColor = Color.DarkGreen;
            btn_cliente_guardar.Enabled = false;
            btn_cliente_guardar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_cliente_guardar.ForeColor = SystemColors.ControlLight;
            btn_cliente_guardar.Location = new Point(4, 212);
            btn_cliente_guardar.Name = "btn_cliente_guardar";
            btn_cliente_guardar.Size = new Size(118, 38);
            btn_cliente_guardar.TabIndex = 7;
            btn_cliente_guardar.Text = "Alta";
            btn_cliente_guardar.UseVisualStyleBackColor = false;
            btn_cliente_guardar.Click += btn_cliente_guardar_Click;
            // 
            // btn_cliente_baja
            // 
            btn_cliente_baja.BackColor = Color.Firebrick;
            btn_cliente_baja.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_cliente_baja.ForeColor = SystemColors.ControlLight;
            btn_cliente_baja.Location = new Point(122, 212);
            btn_cliente_baja.Name = "btn_cliente_baja";
            btn_cliente_baja.Size = new Size(118, 38);
            btn_cliente_baja.TabIndex = 8;
            btn_cliente_baja.Text = "Baja";
            btn_cliente_baja.UseVisualStyleBackColor = false;
            // 
            // btn_ciente_modificar
            // 
            btn_ciente_modificar.BackColor = Color.DimGray;
            btn_ciente_modificar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_ciente_modificar.ForeColor = SystemColors.ButtonFace;
            btn_ciente_modificar.Location = new Point(240, 212);
            btn_ciente_modificar.Name = "btn_ciente_modificar";
            btn_ciente_modificar.Size = new Size(118, 38);
            btn_ciente_modificar.TabIndex = 9;
            btn_ciente_modificar.Text = "Modificar";
            btn_ciente_modificar.UseVisualStyleBackColor = false;
            btn_ciente_modificar.Click += btn_ciente_modificar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 8.5F);
            label3.Location = new Point(12, 107);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 12;
            label3.Text = " Calle";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 8.5F);
            label4.Location = new Point(137, 107);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 13;
            label4.Text = "Altura";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 8.5F);
            label5.Location = new Point(262, 107);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 14;
            label5.Text = "Localidad";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 8.5F);
            label8.Location = new Point(12, 161);
            label8.Name = "label8";
            label8.Size = new Size(57, 15);
            label8.TabIndex = 17;
            label8.Text = "Provincia";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 8.5F);
            label9.Location = new Point(137, 161);
            label9.Name = "label9";
            label9.Size = new Size(31, 15);
            label9.TabIndex = 18;
            label9.Text = "Pais";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 8.5F);
            label10.Location = new Point(265, 161);
            label10.Name = "label10";
            label10.Size = new Size(82, 15);
            label10.TabIndex = 19;
            label10.Text = "Codigo postal";
            // 
            // txt_in_direccion_provincia
            // 
            txt_in_direccion_provincia.BackColor = SystemColors.ControlLight;
            txt_in_direccion_provincia.ForeColor = SystemColors.ControlText;
            txt_in_direccion_provincia.Location = new Point(12, 179);
            txt_in_direccion_provincia.Name = "txt_in_direccion_provincia";
            txt_in_direccion_provincia.Size = new Size(119, 23);
            txt_in_direccion_provincia.TabIndex = 20;
            // 
            // txt_in_direccion_codigo_postal
            // 
            txt_in_direccion_codigo_postal.BackColor = SystemColors.ControlLight;
            txt_in_direccion_codigo_postal.ForeColor = SystemColors.ControlText;
            txt_in_direccion_codigo_postal.Location = new Point(262, 179);
            txt_in_direccion_codigo_postal.Name = "txt_in_direccion_codigo_postal";
            txt_in_direccion_codigo_postal.Size = new Size(119, 23);
            txt_in_direccion_codigo_postal.TabIndex = 22;
            // 
            // txt_in_contacto_nombre
            // 
            txt_in_contacto_nombre.BackColor = SystemColors.ControlLight;
            txt_in_contacto_nombre.ForeColor = SystemColors.ControlText;
            txt_in_contacto_nombre.Location = new Point(7, 126);
            txt_in_contacto_nombre.Name = "txt_in_contacto_nombre";
            txt_in_contacto_nombre.Size = new Size(100, 23);
            txt_in_contacto_nombre.TabIndex = 23;
            // 
            // txt_in_contacto_telefono
            // 
            txt_in_contacto_telefono.BackColor = SystemColors.ControlLight;
            txt_in_contacto_telefono.ForeColor = SystemColors.ControlText;
            txt_in_contacto_telefono.Location = new Point(135, 126);
            txt_in_contacto_telefono.Name = "txt_in_contacto_telefono";
            txt_in_contacto_telefono.Size = new Size(100, 23);
            txt_in_contacto_telefono.TabIndex = 24;
            // 
            // txt_in_contacto_sector
            // 
            txt_in_contacto_sector.BackColor = SystemColors.ControlLight;
            txt_in_contacto_sector.ForeColor = SystemColors.ControlText;
            txt_in_contacto_sector.Location = new Point(7, 180);
            txt_in_contacto_sector.Name = "txt_in_contacto_sector";
            txt_in_contacto_sector.Size = new Size(100, 23);
            txt_in_contacto_sector.TabIndex = 25;
            // 
            // txt_in_contacto_email
            // 
            txt_in_contacto_email.BackColor = SystemColors.ControlLight;
            txt_in_contacto_email.ForeColor = SystemColors.ControlText;
            txt_in_contacto_email.Location = new Point(135, 180);
            txt_in_contacto_email.Name = "txt_in_contacto_email";
            txt_in_contacto_email.Size = new Size(100, 23);
            txt_in_contacto_email.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 8.5F);
            label1.Location = new Point(30, 108);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 27;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.5F);
            label2.Location = new Point(153, 108);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 28;
            label2.Text = "Telefono";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 8.5F);
            label6.Location = new Point(33, 162);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 29;
            label6.Text = "Sector";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 8.5F);
            label7.Location = new Point(164, 162);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 30;
            label7.Text = "Email";
            // 
            // txt_in_cliente_nombre
            // 
            txt_in_cliente_nombre.BackColor = SystemColors.ControlLight;
            txt_in_cliente_nombre.ForeColor = SystemColors.ControlText;
            txt_in_cliente_nombre.Location = new Point(12, 61);
            txt_in_cliente_nombre.Name = "txt_in_cliente_nombre";
            txt_in_cliente_nombre.Size = new Size(110, 23);
            txt_in_cliente_nombre.TabIndex = 31;
            // 
            // txt_in_cliente_razon_social
            // 
            txt_in_cliente_razon_social.BackColor = SystemColors.ControlLight;
            txt_in_cliente_razon_social.ForeColor = SystemColors.ControlText;
            txt_in_cliente_razon_social.Location = new Point(127, 61);
            txt_in_cliente_razon_social.Name = "txt_in_cliente_razon_social";
            txt_in_cliente_razon_social.Size = new Size(110, 23);
            txt_in_cliente_razon_social.TabIndex = 32;
            // 
            // txt_in_cliente_dni_cuit
            // 
            txt_in_cliente_dni_cuit.BackColor = SystemColors.ControlLight;
            txt_in_cliente_dni_cuit.ForeColor = SystemColors.ControlText;
            txt_in_cliente_dni_cuit.Location = new Point(242, 61);
            txt_in_cliente_dni_cuit.Name = "txt_in_cliente_dni_cuit";
            txt_in_cliente_dni_cuit.Size = new Size(110, 23);
            txt_in_cliente_dni_cuit.TabIndex = 33;
            // 
            // txt_in_cliente_limite_de_credito
            // 
            txt_in_cliente_limite_de_credito.BackColor = SystemColors.ControlLight;
            txt_in_cliente_limite_de_credito.ForeColor = SystemColors.ControlText;
            txt_in_cliente_limite_de_credito.Location = new Point(12, 116);
            txt_in_cliente_limite_de_credito.Name = "txt_in_cliente_limite_de_credito";
            txt_in_cliente_limite_de_credito.Size = new Size(110, 23);
            txt_in_cliente_limite_de_credito.TabIndex = 34;
            // 
            // txt_in_cliente_descuento_general
            // 
            txt_in_cliente_descuento_general.BackColor = SystemColors.ControlLight;
            txt_in_cliente_descuento_general.ForeColor = SystemColors.ControlText;
            txt_in_cliente_descuento_general.Location = new Point(127, 116);
            txt_in_cliente_descuento_general.Name = "txt_in_cliente_descuento_general";
            txt_in_cliente_descuento_general.Size = new Size(110, 23);
            txt_in_cliente_descuento_general.TabIndex = 35;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 8.5F);
            label11.Location = new Point(10, 43);
            label11.Name = "label11";
            label11.Size = new Size(52, 15);
            label11.TabIndex = 37;
            label11.Text = "Nombre";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 8.5F);
            label12.Location = new Point(125, 43);
            label12.Name = "label12";
            label12.Size = new Size(80, 15);
            label12.TabIndex = 38;
            label12.Text = "Razon Social";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 8.5F);
            label13.Location = new Point(240, 43);
            label13.Name = "label13";
            label13.Size = new Size(58, 15);
            label13.TabIndex = 39;
            label13.Text = "DNI/CUIT";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 8.5F);
            label14.Location = new Point(10, 98);
            label14.Name = "label14";
            label14.Size = new Size(98, 15);
            label14.TabIndex = 40;
            label14.Text = "Limite de credito";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 8.5F);
            label15.Location = new Point(125, 98);
            label15.Name = "label15";
            label15.Size = new Size(113, 15);
            label15.TabIndex = 41;
            label15.Text = "Descuento General";
            label15.Click += label15_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 8.5F);
            label16.Location = new Point(11, 158);
            label16.Name = "label16";
            label16.Size = new Size(113, 15);
            label16.TabIndex = 42;
            label16.Text = "Estado de Actividad";
            // 
            // chc_in_cliente_activo
            // 
            chc_in_cliente_activo.Checked = true;
            chc_in_cliente_activo.CheckState = CheckState.Checked;
            chc_in_cliente_activo.Enabled = false;
            chc_in_cliente_activo.FlatAppearance.BorderSize = 4;
            chc_in_cliente_activo.Font = new Font("Segoe UI", 9F);
            chc_in_cliente_activo.Location = new Point(15, 174);
            chc_in_cliente_activo.Name = "chc_in_cliente_activo";
            chc_in_cliente_activo.Size = new Size(77, 22);
            chc_in_cliente_activo.TabIndex = 46;
            chc_in_cliente_activo.Text = "Activo";
            chc_in_cliente_activo.UseVisualStyleBackColor = true;
            chc_in_cliente_activo.CheckedChanged += chc_in_cliente_activo_CheckedChanged;
            // 
            // grp_contenedor_cliente
            // 
            grp_contenedor_cliente.Controls.Add(txt_in_cliente_nombre);
            grp_contenedor_cliente.Controls.Add(chc_in_cliente_activo);
            grp_contenedor_cliente.Controls.Add(txt_in_cliente_razon_social);
            grp_contenedor_cliente.Controls.Add(txt_in_cliente_dni_cuit);
            grp_contenedor_cliente.Controls.Add(txt_in_cliente_limite_de_credito);
            grp_contenedor_cliente.Controls.Add(txt_in_cliente_descuento_general);
            grp_contenedor_cliente.Controls.Add(label16);
            grp_contenedor_cliente.Controls.Add(label11);
            grp_contenedor_cliente.Controls.Add(label15);
            grp_contenedor_cliente.Controls.Add(label12);
            grp_contenedor_cliente.Controls.Add(label14);
            grp_contenedor_cliente.Controls.Add(label13);
            grp_contenedor_cliente.Controls.Add(btn_ciente_modificar);
            grp_contenedor_cliente.Controls.Add(btn_cliente_guardar);
            grp_contenedor_cliente.Controls.Add(btn_cliente_baja);
            grp_contenedor_cliente.Enabled = false;
            grp_contenedor_cliente.ForeColor = SystemColors.ControlLight;
            grp_contenedor_cliente.Location = new Point(8, 2);
            grp_contenedor_cliente.Name = "grp_contenedor_cliente";
            grp_contenedor_cliente.Size = new Size(362, 256);
            grp_contenedor_cliente.TabIndex = 47;
            grp_contenedor_cliente.TabStop = false;
            grp_contenedor_cliente.Text = "Cliente";
            // 
            // grp_contenedor_direccion
            // 
            grp_contenedor_direccion.Controls.Add(rdb_in_modificar_direccion);
            grp_contenedor_direccion.Controls.Add(btn_direccion_eliminar);
            grp_contenedor_direccion.Controls.Add(btn_direccion_guardar);
            grp_contenedor_direccion.Controls.Add(rdb_in_nueva_direccion);
            grp_contenedor_direccion.Controls.Add(cmb_in_direcciones_guardadas);
            grp_contenedor_direccion.Controls.Add(txt_in_direcion_calle);
            grp_contenedor_direccion.Controls.Add(txt_in_direccion_altura);
            grp_contenedor_direccion.Controls.Add(txt_in_direccion_localidad);
            grp_contenedor_direccion.Controls.Add(label3);
            grp_contenedor_direccion.Controls.Add(label4);
            grp_contenedor_direccion.Controls.Add(label5);
            grp_contenedor_direccion.Controls.Add(label8);
            grp_contenedor_direccion.Controls.Add(label9);
            grp_contenedor_direccion.Controls.Add(label10);
            grp_contenedor_direccion.Controls.Add(txt_in_direccion_provincia);
            grp_contenedor_direccion.Controls.Add(txt_in_direccion_pais);
            grp_contenedor_direccion.Controls.Add(txt_in_direccion_codigo_postal);
            grp_contenedor_direccion.Enabled = false;
            grp_contenedor_direccion.ForeColor = SystemColors.ControlLight;
            grp_contenedor_direccion.Location = new Point(376, 2);
            grp_contenedor_direccion.Name = "grp_contenedor_direccion";
            grp_contenedor_direccion.Size = new Size(395, 256);
            grp_contenedor_direccion.TabIndex = 48;
            grp_contenedor_direccion.TabStop = false;
            grp_contenedor_direccion.Text = "Direccion";
            // 
            // rdb_in_modificar_direccion
            // 
            rdb_in_modificar_direccion.Appearance = Appearance.Button;
            rdb_in_modificar_direccion.Checked = true;
            rdb_in_modificar_direccion.Font = new Font("Microsoft Sans Serif", 8.5F);
            rdb_in_modificar_direccion.ForeColor = SystemColors.ControlText;
            rdb_in_modificar_direccion.Location = new Point(6, 14);
            rdb_in_modificar_direccion.Name = "rdb_in_modificar_direccion";
            rdb_in_modificar_direccion.Size = new Size(197, 40);
            rdb_in_modificar_direccion.TabIndex = 60;
            rdb_in_modificar_direccion.TabStop = true;
            rdb_in_modificar_direccion.Text = "Modificar existente";
            rdb_in_modificar_direccion.TextAlign = ContentAlignment.MiddleCenter;
            rdb_in_modificar_direccion.UseVisualStyleBackColor = true;
            rdb_in_modificar_direccion.CheckedChanged += rdb_in_modificar_direccion_CheckedChanged;
            // 
            // btn_direccion_eliminar
            // 
            btn_direccion_eliminar.BackColor = Color.Firebrick;
            btn_direccion_eliminar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_direccion_eliminar.ForeColor = SystemColors.ControlLight;
            btn_direccion_eliminar.Location = new Point(199, 212);
            btn_direccion_eliminar.Name = "btn_direccion_eliminar";
            btn_direccion_eliminar.Size = new Size(193, 38);
            btn_direccion_eliminar.TabIndex = 56;
            btn_direccion_eliminar.Text = "Eliminar";
            btn_direccion_eliminar.UseVisualStyleBackColor = false;
            btn_direccion_eliminar.Click += btn_direccion_eliminar_Click;
            // 
            // btn_direccion_guardar
            // 
            btn_direccion_guardar.BackColor = Color.DarkGreen;
            btn_direccion_guardar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_direccion_guardar.ForeColor = SystemColors.ControlLight;
            btn_direccion_guardar.Location = new Point(6, 212);
            btn_direccion_guardar.Name = "btn_direccion_guardar";
            btn_direccion_guardar.Size = new Size(193, 38);
            btn_direccion_guardar.TabIndex = 55;
            btn_direccion_guardar.Text = "Guardar";
            btn_direccion_guardar.UseVisualStyleBackColor = false;
            btn_direccion_guardar.Click += btn_direccion_guardar_Click;
            // 
            // rdb_in_nueva_direccion
            // 
            rdb_in_nueva_direccion.Appearance = Appearance.Button;
            rdb_in_nueva_direccion.Font = new Font("Microsoft Sans Serif", 8.5F);
            rdb_in_nueva_direccion.ForeColor = SystemColors.ControlText;
            rdb_in_nueva_direccion.Location = new Point(204, 14);
            rdb_in_nueva_direccion.Name = "rdb_in_nueva_direccion";
            rdb_in_nueva_direccion.Size = new Size(185, 40);
            rdb_in_nueva_direccion.TabIndex = 54;
            rdb_in_nueva_direccion.TabStop = true;
            rdb_in_nueva_direccion.Text = "Cargar una nueva";
            rdb_in_nueva_direccion.TextAlign = ContentAlignment.MiddleCenter;
            rdb_in_nueva_direccion.UseVisualStyleBackColor = true;
            rdb_in_nueva_direccion.CheckedChanged += rdb_in_nueva_direccion_CheckedChanged;
            // 
            // cmb_in_direcciones_guardadas
            // 
            cmb_in_direcciones_guardadas.BackColor = SystemColors.ControlLight;
            cmb_in_direcciones_guardadas.Font = new Font("Segoe UI", 9.7F);
            cmb_in_direcciones_guardadas.ForeColor = SystemColors.ControlText;
            cmb_in_direcciones_guardadas.FormattingEnabled = true;
            cmb_in_direcciones_guardadas.Location = new Point(6, 60);
            cmb_in_direcciones_guardadas.Name = "cmb_in_direcciones_guardadas";
            cmb_in_direcciones_guardadas.Size = new Size(383, 25);
            cmb_in_direcciones_guardadas.TabIndex = 52;
            cmb_in_direcciones_guardadas.SelectedIndexChanged += cmb_in_direcciones_guardadas_SelectedIndexChanged;
            // 
            // grp_contenedor_contacto
            // 
            grp_contenedor_contacto.BackColor = Color.FromArgb(29, 29, 31);
            grp_contenedor_contacto.Controls.Add(rdb_in_modificar_contacto);
            grp_contenedor_contacto.Controls.Add(btn_contacto_eliminar);
            grp_contenedor_contacto.Controls.Add(btn_contacto_guardar);
            grp_contenedor_contacto.Controls.Add(rdb_in_nuevo_contacto);
            grp_contenedor_contacto.Controls.Add(cmb_in_contactos_guardados);
            grp_contenedor_contacto.Controls.Add(txt_in_contacto_nombre);
            grp_contenedor_contacto.Controls.Add(txt_in_contacto_telefono);
            grp_contenedor_contacto.Controls.Add(txt_in_contacto_sector);
            grp_contenedor_contacto.Controls.Add(txt_in_contacto_email);
            grp_contenedor_contacto.Controls.Add(label7);
            grp_contenedor_contacto.Controls.Add(label1);
            grp_contenedor_contacto.Controls.Add(label6);
            grp_contenedor_contacto.Controls.Add(label2);
            grp_contenedor_contacto.Enabled = false;
            grp_contenedor_contacto.ForeColor = SystemColors.ControlLight;
            grp_contenedor_contacto.Location = new Point(777, 2);
            grp_contenedor_contacto.Name = "grp_contenedor_contacto";
            grp_contenedor_contacto.Size = new Size(243, 256);
            grp_contenedor_contacto.TabIndex = 49;
            grp_contenedor_contacto.TabStop = false;
            grp_contenedor_contacto.Text = "Contacto de cliente";
            // 
            // rdb_in_modificar_contacto
            // 
            rdb_in_modificar_contacto.Appearance = Appearance.Button;
            rdb_in_modificar_contacto.Checked = true;
            rdb_in_modificar_contacto.Font = new Font("Microsoft Sans Serif", 8.5F);
            rdb_in_modificar_contacto.ForeColor = SystemColors.ControlText;
            rdb_in_modificar_contacto.Location = new Point(122, 14);
            rdb_in_modificar_contacto.Name = "rdb_in_modificar_contacto";
            rdb_in_modificar_contacto.Size = new Size(116, 40);
            rdb_in_modificar_contacto.TabIndex = 59;
            rdb_in_modificar_contacto.TabStop = true;
            rdb_in_modificar_contacto.Text = "Modificar existente";
            rdb_in_modificar_contacto.TextAlign = ContentAlignment.MiddleCenter;
            rdb_in_modificar_contacto.UseVisualStyleBackColor = true;
            rdb_in_modificar_contacto.CheckedChanged += rdb_in_modificar_contacto_CheckedChanged;
            // 
            // btn_contacto_eliminar
            // 
            btn_contacto_eliminar.BackColor = Color.Firebrick;
            btn_contacto_eliminar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_contacto_eliminar.ForeColor = SystemColors.ControlLight;
            btn_contacto_eliminar.Location = new Point(122, 212);
            btn_contacto_eliminar.Name = "btn_contacto_eliminar";
            btn_contacto_eliminar.Size = new Size(116, 38);
            btn_contacto_eliminar.TabIndex = 58;
            btn_contacto_eliminar.Text = "Eliminar";
            btn_contacto_eliminar.UseVisualStyleBackColor = false;
            // 
            // btn_contacto_guardar
            // 
            btn_contacto_guardar.BackColor = Color.DarkGreen;
            btn_contacto_guardar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_contacto_guardar.ForeColor = SystemColors.ControlLight;
            btn_contacto_guardar.Location = new Point(6, 212);
            btn_contacto_guardar.Name = "btn_contacto_guardar";
            btn_contacto_guardar.Size = new Size(116, 38);
            btn_contacto_guardar.TabIndex = 57;
            btn_contacto_guardar.Text = "Guardar";
            btn_contacto_guardar.UseVisualStyleBackColor = false;
            btn_contacto_guardar.Click += btn_contacto_guardar_Click_1;
            // 
            // rdb_in_nuevo_contacto
            // 
            rdb_in_nuevo_contacto.Appearance = Appearance.Button;
            rdb_in_nuevo_contacto.Font = new Font("Microsoft Sans Serif", 8.5F);
            rdb_in_nuevo_contacto.ForeColor = SystemColors.ControlText;
            rdb_in_nuevo_contacto.Location = new Point(7, 14);
            rdb_in_nuevo_contacto.Name = "rdb_in_nuevo_contacto";
            rdb_in_nuevo_contacto.Size = new Size(116, 40);
            rdb_in_nuevo_contacto.TabIndex = 55;
            rdb_in_nuevo_contacto.TabStop = true;
            rdb_in_nuevo_contacto.Text = "Cargar uno nuevo";
            rdb_in_nuevo_contacto.TextAlign = ContentAlignment.MiddleCenter;
            rdb_in_nuevo_contacto.UseVisualStyleBackColor = true;
            rdb_in_nuevo_contacto.CheckedChanged += rdb_in_nuevo_contacto_CheckedChanged;
            // 
            // cmb_in_contactos_guardados
            // 
            cmb_in_contactos_guardados.BackColor = SystemColors.ControlLight;
            cmb_in_contactos_guardados.Font = new Font("Segoe UI", 9.7F);
            cmb_in_contactos_guardados.ForeColor = SystemColors.ControlText;
            cmb_in_contactos_guardados.FormattingEnabled = true;
            cmb_in_contactos_guardados.Location = new Point(7, 60);
            cmb_in_contactos_guardados.Name = "cmb_in_contactos_guardados";
            cmb_in_contactos_guardados.Size = new Size(228, 25);
            cmb_in_contactos_guardados.TabIndex = 55;
            cmb_in_contactos_guardados.SelectedIndexChanged += cmb_in_contactos_guardados_SelectedIndexChanged;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.MidnightBlue;
            groupBox3.Controls.Add(lbl_out_cliente_seleccionado);
            groupBox3.Controls.Add(button2);
            groupBox3.Controls.Add(button1);
            groupBox3.Controls.Add(chc_in_seccion_nota_de_credito);
            groupBox3.Controls.Add(rdb_in_modificar_cliente);
            groupBox3.Controls.Add(rdb_in_nuevo_cliente);
            groupBox3.Controls.Add(label20);
            groupBox3.Controls.Add(cmb_in_lista_de_clientes);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(chc_in_seccion_contactos);
            groupBox3.Controls.Add(chc_in_seccion_direcciones);
            groupBox3.Controls.Add(chc_in_seccion_cliente);
            groupBox3.ForeColor = SystemColors.HighlightText;
            groupBox3.Location = new Point(1026, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(249, 655);
            groupBox3.TabIndex = 52;
            groupBox3.TabStop = false;
            groupBox3.Text = "Selector de clientes";
            // 
            // lbl_out_cliente_seleccionado
            // 
            lbl_out_cliente_seleccionado.BackColor = SystemColors.HotTrack;
            lbl_out_cliente_seleccionado.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_out_cliente_seleccionado.ForeColor = SystemColors.HighlightText;
            lbl_out_cliente_seleccionado.Location = new Point(1, 15);
            lbl_out_cliente_seleccionado.Name = "lbl_out_cliente_seleccionado";
            lbl_out_cliente_seleccionado.Size = new Size(245, 62);
            lbl_out_cliente_seleccionado.TabIndex = 53;
            lbl_out_cliente_seleccionado.Text = "**Seleccione un cliente**";
            lbl_out_cliente_seleccionado.TextAlign = ContentAlignment.MiddleCenter;
            lbl_out_cliente_seleccionado.Click += lbl_out_cliente_seleccionado_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ControlLight;
            button2.Location = new Point(6, 537);
            button2.Name = "button2";
            button2.Size = new Size(237, 53);
            button2.TabIndex = 55;
            button2.Text = "CANCELAR";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ControlLight;
            button1.Location = new Point(6, 596);
            button1.Name = "button1";
            button1.Size = new Size(237, 53);
            button1.TabIndex = 54;
            button1.Text = "VOLVER/CERRAR";
            button1.UseVisualStyleBackColor = false;
            // 
            // chc_in_seccion_nota_de_credito
            // 
            chc_in_seccion_nota_de_credito.AutoSize = true;
            chc_in_seccion_nota_de_credito.Enabled = false;
            chc_in_seccion_nota_de_credito.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chc_in_seccion_nota_de_credito.Location = new Point(15, 221);
            chc_in_seccion_nota_de_credito.Name = "chc_in_seccion_nota_de_credito";
            chc_in_seccion_nota_de_credito.Size = new Size(78, 34);
            chc_in_seccion_nota_de_credito.TabIndex = 59;
            chc_in_seccion_nota_de_credito.Text = "Notas de \r\nCredito";
            chc_in_seccion_nota_de_credito.UseVisualStyleBackColor = true;
            chc_in_seccion_nota_de_credito.CheckedChanged += chc_in_seccion_nota_de_credito_CheckedChanged;
            // 
            // rdb_in_modificar_cliente
            // 
            rdb_in_modificar_cliente.AutoSize = true;
            rdb_in_modificar_cliente.Checked = true;
            rdb_in_modificar_cliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdb_in_modificar_cliente.Location = new Point(120, 80);
            rdb_in_modificar_cliente.Name = "rdb_in_modificar_cliente";
            rdb_in_modificar_cliente.Size = new Size(119, 19);
            rdb_in_modificar_cliente.TabIndex = 58;
            rdb_in_modificar_cliente.TabStop = true;
            rdb_in_modificar_cliente.Text = "Modificar cliente";
            rdb_in_modificar_cliente.UseVisualStyleBackColor = true;
            rdb_in_modificar_cliente.CheckedChanged += rdb_in_modificar_cliente_CheckedChanged;
            // 
            // rdb_in_nuevo_cliente
            // 
            rdb_in_nuevo_cliente.AutoSize = true;
            rdb_in_nuevo_cliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rdb_in_nuevo_cliente.Location = new Point(11, 80);
            rdb_in_nuevo_cliente.Name = "rdb_in_nuevo_cliente";
            rdb_in_nuevo_cliente.Size = new Size(103, 19);
            rdb_in_nuevo_cliente.TabIndex = 57;
            rdb_in_nuevo_cliente.Text = "Nuevo cliente";
            rdb_in_nuevo_cliente.UseVisualStyleBackColor = true;
            rdb_in_nuevo_cliente.CheckedChanged += rdb_in_nuevo_cliente_CheckedChanged;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label20.Location = new Point(15, 112);
            label20.Name = "label20";
            label20.Size = new Size(95, 15);
            label20.TabIndex = 56;
            label20.Text = "Lista de clientes";
            // 
            // cmb_in_lista_de_clientes
            // 
            cmb_in_lista_de_clientes.FormattingEnabled = true;
            cmb_in_lista_de_clientes.Location = new Point(11, 130);
            cmb_in_lista_de_clientes.Name = "cmb_in_lista_de_clientes";
            cmb_in_lista_de_clientes.Size = new Size(200, 23);
            cmb_in_lista_de_clientes.TabIndex = 4;
            cmb_in_lista_de_clientes.SelectedIndexChanged += cmb_in_lista_de_clientes_SelectedIndexChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label18.Location = new Point(4, 162);
            label18.Name = "label18";
            label18.Size = new Size(117, 15);
            label18.TabIndex = 3;
            label18.Text = "Cargar o modificar...\r\n";
            // 
            // chc_in_seccion_contactos
            // 
            chc_in_seccion_contactos.AutoSize = true;
            chc_in_seccion_contactos.Enabled = false;
            chc_in_seccion_contactos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chc_in_seccion_contactos.Location = new Point(110, 224);
            chc_in_seccion_contactos.Name = "chc_in_seccion_contactos";
            chc_in_seccion_contactos.Size = new Size(81, 34);
            chc_in_seccion_contactos.TabIndex = 2;
            chc_in_seccion_contactos.Text = "Grupo de\r\nContactos";
            chc_in_seccion_contactos.UseVisualStyleBackColor = true;
            chc_in_seccion_contactos.CheckedChanged += chc_in_seccion_contactos_CheckedChanged;
            // 
            // chc_in_seccion_direcciones
            // 
            chc_in_seccion_direcciones.AutoSize = true;
            chc_in_seccion_direcciones.Enabled = false;
            chc_in_seccion_direcciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chc_in_seccion_direcciones.Location = new Point(113, 181);
            chc_in_seccion_direcciones.Name = "chc_in_seccion_direcciones";
            chc_in_seccion_direcciones.Size = new Size(93, 34);
            chc_in_seccion_direcciones.TabIndex = 1;
            chc_in_seccion_direcciones.Text = "Conjunto de\r\nDirecciones";
            chc_in_seccion_direcciones.UseVisualStyleBackColor = true;
            chc_in_seccion_direcciones.CheckedChanged += chc_in_seccion_direcciones_CheckedChanged;
            // 
            // chc_in_seccion_cliente
            // 
            chc_in_seccion_cliente.AutoSize = true;
            chc_in_seccion_cliente.Enabled = false;
            chc_in_seccion_cliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chc_in_seccion_cliente.Location = new Point(15, 181);
            chc_in_seccion_cliente.Name = "chc_in_seccion_cliente";
            chc_in_seccion_cliente.Size = new Size(78, 34);
            chc_in_seccion_cliente.TabIndex = 0;
            chc_in_seccion_cliente.Text = "Datos del\r\ncliente";
            chc_in_seccion_cliente.UseVisualStyleBackColor = true;
            chc_in_seccion_cliente.CheckedChanged += chc_in_seccion_cliente_CheckedChanged;
            // 
            // timer_proceso_nuevo_cliente
            // 
            timer_proceso_nuevo_cliente.Interval = 500;
            timer_proceso_nuevo_cliente.Tick += timer_proceso_nuevo_cliente_Tick;
            // 
            // grp_contenedor_nota_de_credito
            // 
            grp_contenedor_nota_de_credito.BackColor = Color.Transparent;
            grp_contenedor_nota_de_credito.BackgroundImageLayout = ImageLayout.None;
            grp_contenedor_nota_de_credito.Controls.Add(label17);
            grp_contenedor_nota_de_credito.Controls.Add(panel1);
            grp_contenedor_nota_de_credito.Enabled = false;
            grp_contenedor_nota_de_credito.ForeColor = SystemColors.ActiveCaptionText;
            grp_contenedor_nota_de_credito.Location = new Point(8, 264);
            grp_contenedor_nota_de_credito.Name = "grp_contenedor_nota_de_credito";
            grp_contenedor_nota_de_credito.Size = new Size(1012, 393);
            grp_contenedor_nota_de_credito.TabIndex = 56;
            grp_contenedor_nota_de_credito.TabStop = false;
            grp_contenedor_nota_de_credito.Enter += groupBox1_Enter;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.FromArgb(29, 29, 31);
            label17.ForeColor = SystemColors.ControlLight;
            label17.Location = new Point(7, 1);
            label17.Name = "label17";
            label17.Size = new Size(150, 15);
            label17.TabIndex = 58;
            label17.Text = "Notas de Credito a Clientes";
            // 
            // panel1
            // 
            panel1.Controls.Add(label21);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(dtg_Facturas_de_ventas);
            panel1.Controls.Add(dtg_Nota_Credito);
            panel1.Controls.Add(dtg_factura_detalles);
            panel1.Controls.Add(btn_Notas_guardar);
            panel1.Controls.Add(btn_Notas_eliminar);
            panel1.Controls.Add(btn_Notas_nueva);
            panel1.Controls.Add(grp_contenedor_lineas_nc);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = SystemColors.ControlLight;
            panel1.Location = new Point(3, 19);
            panel1.Name = "panel1";
            panel1.Size = new Size(1006, 371);
            panel1.TabIndex = 57;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.FromArgb(29, 29, 31);
            label21.ForeColor = SystemColors.ControlLight;
            label21.Location = new Point(10, 157);
            label21.Name = "label21";
            label21.Size = new Size(123, 15);
            label21.TabIndex = 77;
            label21.Text = "Lista Notas de Credito";
            // 
            // button3
            // 
            button3.Location = new Point(137, 132);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 75;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dtg_Facturas_de_ventas
            // 
            dtg_Facturas_de_ventas.AllowUserToAddRows = false;
            dtg_Facturas_de_ventas.AllowUserToDeleteRows = false;
            dtg_Facturas_de_ventas.AllowUserToResizeRows = false;
            dtg_Facturas_de_ventas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtg_Facturas_de_ventas.BackgroundColor = Color.DarkSlateGray;
            dtg_Facturas_de_ventas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlLight;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dtg_Facturas_de_ventas.DefaultCellStyle = dataGridViewCellStyle1;
            dtg_Facturas_de_ventas.Location = new Point(3, 0);
            dtg_Facturas_de_ventas.Name = "dtg_Facturas_de_ventas";
            dtg_Facturas_de_ventas.ReadOnly = true;
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dtg_Facturas_de_ventas.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dtg_Facturas_de_ventas.ScrollBars = ScrollBars.Vertical;
            dtg_Facturas_de_ventas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtg_Facturas_de_ventas.Size = new Size(474, 98);
            dtg_Facturas_de_ventas.TabIndex = 0;
            dtg_Facturas_de_ventas.CellClick += dtg_Facturas_de_ventas_CellClick;
            dtg_Facturas_de_ventas.CellContentClick += dataGridView1_CellContentClick;
            // 
            // dtg_Nota_Credito
            // 
            dtg_Nota_Credito.AllowUserToAddRows = false;
            dtg_Nota_Credito.AllowUserToDeleteRows = false;
            dtg_Nota_Credito.AllowUserToResizeRows = false;
            dtg_Nota_Credito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtg_Nota_Credito.BackgroundColor = Color.DarkSlateGray;
            dtg_Nota_Credito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.LemonChiffon;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlLight;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dtg_Nota_Credito.DefaultCellStyle = dataGridViewCellStyle3;
            dtg_Nota_Credito.Location = new Point(3, 174);
            dtg_Nota_Credito.MultiSelect = false;
            dtg_Nota_Credito.Name = "dtg_Nota_Credito";
            dtg_Nota_Credito.ReadOnly = true;
            dtg_Nota_Credito.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dtg_Nota_Credito.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dtg_Nota_Credito.ScrollBars = ScrollBars.Vertical;
            dtg_Nota_Credito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtg_Nota_Credito.Size = new Size(476, 116);
            dtg_Nota_Credito.TabIndex = 63;
            dtg_Nota_Credito.CellClick += dtg_Nota_Credito_CellClick;
            dtg_Nota_Credito.CellContentClick += dtg_Nota_Credito_CellContentClick;
            // 
            // dtg_factura_detalles
            // 
            dtg_factura_detalles.AllowUserToAddRows = false;
            dtg_factura_detalles.AllowUserToDeleteRows = false;
            dtg_factura_detalles.BackgroundColor = Color.DarkSlateGray;
            dtg_factura_detalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlLight;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dtg_factura_detalles.DefaultCellStyle = dataGridViewCellStyle5;
            dtg_factura_detalles.Enabled = false;
            dtg_factura_detalles.Location = new Point(479, 0);
            dtg_factura_detalles.MultiSelect = false;
            dtg_factura_detalles.Name = "dtg_factura_detalles";
            dtg_factura_detalles.ReadOnly = true;
            dtg_factura_detalles.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dtg_factura_detalles.ScrollBars = ScrollBars.Vertical;
            dtg_factura_detalles.Size = new Size(519, 98);
            dtg_factura_detalles.TabIndex = 74;
            // 
            // btn_Notas_guardar
            // 
            btn_Notas_guardar.BackColor = Color.DarkGreen;
            btn_Notas_guardar.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_Notas_guardar.ForeColor = SystemColors.ButtonFace;
            btn_Notas_guardar.Location = new Point(2, 321);
            btn_Notas_guardar.Name = "btn_Notas_guardar";
            btn_Notas_guardar.Size = new Size(477, 48);
            btn_Notas_guardar.TabIndex = 72;
            btn_Notas_guardar.Text = "GUARDAR LA NUEVA NOTA DE CREDITO";
            btn_Notas_guardar.UseVisualStyleBackColor = false;
            btn_Notas_guardar.Click += btn_Notas_guardar_Click;
            // 
            // btn_Notas_eliminar
            // 
            btn_Notas_eliminar.BackColor = Color.Firebrick;
            btn_Notas_eliminar.FlatStyle = FlatStyle.Flat;
            btn_Notas_eliminar.Font = new Font("Leelawadee UI", 10F, FontStyle.Bold);
            btn_Notas_eliminar.ForeColor = SystemColors.ButtonFace;
            btn_Notas_eliminar.Location = new Point(5, 290);
            btn_Notas_eliminar.Name = "btn_Notas_eliminar";
            btn_Notas_eliminar.Size = new Size(472, 25);
            btn_Notas_eliminar.TabIndex = 71;
            btn_Notas_eliminar.Text = "Eliminar nota de credito seleccionada";
            btn_Notas_eliminar.UseVisualStyleBackColor = false;
            btn_Notas_eliminar.Click += button6_Click;
            // 
            // btn_Notas_nueva
            // 
            btn_Notas_nueva.BackColor = Color.DimGray;
            btn_Notas_nueva.FlatStyle = FlatStyle.Flat;
            btn_Notas_nueva.Font = new Font("Leelawadee UI", 11.25F, FontStyle.Bold);
            btn_Notas_nueva.ForeColor = SystemColors.ButtonFace;
            btn_Notas_nueva.Location = new Point(6, 98);
            btn_Notas_nueva.Name = "btn_Notas_nueva";
            btn_Notas_nueva.Size = new Size(469, 27);
            btn_Notas_nueva.TabIndex = 65;
            btn_Notas_nueva.Text = "Nueva nota de credito sobre factura seleccionada";
            btn_Notas_nueva.UseVisualStyleBackColor = false;
            btn_Notas_nueva.Click += btn_Notas_nueva_Click;
            // 
            // grp_contenedor_lineas_nc
            // 
            grp_contenedor_lineas_nc.Controls.Add(label19);
            grp_contenedor_lineas_nc.Controls.Add(dtg_Nota_Credito_lineas);
            grp_contenedor_lineas_nc.Controls.Add(ud_in_cantidad);
            grp_contenedor_lineas_nc.Controls.Add(cmb_in_producto);
            grp_contenedor_lineas_nc.Controls.Add(btn_Notas_eliminar_linea);
            grp_contenedor_lineas_nc.Controls.Add(btn_Notas_añadir_linea);
            grp_contenedor_lineas_nc.Controls.Add(txt_in_info);
            grp_contenedor_lineas_nc.Enabled = false;
            grp_contenedor_lineas_nc.Location = new Point(480, 157);
            grp_contenedor_lineas_nc.Name = "grp_contenedor_lineas_nc";
            grp_contenedor_lineas_nc.Size = new Size(517, 212);
            grp_contenedor_lineas_nc.TabIndex = 73;
            grp_contenedor_lineas_nc.TabStop = false;
            grp_contenedor_lineas_nc.Enter += groupBox1_Enter_2;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.FromArgb(29, 29, 31);
            label19.ForeColor = SystemColors.ControlLight;
            label19.Location = new Point(6, 0);
            label19.Name = "label19";
            label19.Size = new Size(151, 15);
            label19.TabIndex = 76;
            label19.Text = "Lineas de la nota de credito";
            // 
            // dtg_Nota_Credito_lineas
            // 
            dtg_Nota_Credito_lineas.AllowUserToAddRows = false;
            dtg_Nota_Credito_lineas.AllowUserToDeleteRows = false;
            dtg_Nota_Credito_lineas.AllowUserToResizeRows = false;
            dtg_Nota_Credito_lineas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtg_Nota_Credito_lineas.BackgroundColor = Color.DarkSlateGray;
            dtg_Nota_Credito_lineas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlLight;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dtg_Nota_Credito_lineas.DefaultCellStyle = dataGridViewCellStyle6;
            dtg_Nota_Credito_lineas.Location = new Point(2, 17);
            dtg_Nota_Credito_lineas.MultiSelect = false;
            dtg_Nota_Credito_lineas.Name = "dtg_Nota_Credito_lineas";
            dtg_Nota_Credito_lineas.ReadOnly = true;
            dtg_Nota_Credito_lineas.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dtg_Nota_Credito_lineas.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dtg_Nota_Credito_lineas.ScrollBars = ScrollBars.Vertical;
            dtg_Nota_Credito_lineas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtg_Nota_Credito_lineas.Size = new Size(513, 116);
            dtg_Nota_Credito_lineas.TabIndex = 62;
            dtg_Nota_Credito_lineas.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // ud_in_cantidad
            // 
            ud_in_cantidad.DecimalPlaces = 2;
            ud_in_cantidad.Font = new Font("Segoe UI", 10F);
            ud_in_cantidad.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            ud_in_cantidad.Location = new Point(155, 181);
            ud_in_cantidad.Name = "ud_in_cantidad";
            ud_in_cantidad.Size = new Size(57, 25);
            ud_in_cantidad.TabIndex = 47;
            // 
            // cmb_in_producto
            // 
            cmb_in_producto.Font = new Font("Segoe UI", 10F);
            cmb_in_producto.ForeColor = SystemColors.ControlText;
            cmb_in_producto.FormattingEnabled = true;
            cmb_in_producto.Location = new Point(4, 181);
            cmb_in_producto.Name = "cmb_in_producto";
            cmb_in_producto.Size = new Size(148, 25);
            cmb_in_producto.TabIndex = 66;
            cmb_in_producto.SelectedIndexChanged += cmb_in_producto_SelectedIndexChanged;
            // 
            // btn_Notas_eliminar_linea
            // 
            btn_Notas_eliminar_linea.BackColor = Color.Firebrick;
            btn_Notas_eliminar_linea.FlatStyle = FlatStyle.Flat;
            btn_Notas_eliminar_linea.Font = new Font("Leelawadee UI", 10F, FontStyle.Bold);
            btn_Notas_eliminar_linea.ForeColor = SystemColors.ButtonFace;
            btn_Notas_eliminar_linea.Location = new Point(4, 133);
            btn_Notas_eliminar_linea.Name = "btn_Notas_eliminar_linea";
            btn_Notas_eliminar_linea.Size = new Size(510, 25);
            btn_Notas_eliminar_linea.TabIndex = 70;
            btn_Notas_eliminar_linea.Text = "Eliminar linea seleccionada";
            btn_Notas_eliminar_linea.UseVisualStyleBackColor = false;
            btn_Notas_eliminar_linea.Click += btn_Notas_eliminar_linea_Click;
            // 
            // btn_Notas_añadir_linea
            // 
            btn_Notas_añadir_linea.BackColor = Color.DimGray;
            btn_Notas_añadir_linea.FlatStyle = FlatStyle.Flat;
            btn_Notas_añadir_linea.Font = new Font("Leelawadee UI", 10F, FontStyle.Bold);
            btn_Notas_añadir_linea.ForeColor = SystemColors.ButtonFace;
            btn_Notas_añadir_linea.Location = new Point(359, 178);
            btn_Notas_añadir_linea.Name = "btn_Notas_añadir_linea";
            btn_Notas_añadir_linea.Size = new Size(155, 29);
            btn_Notas_añadir_linea.TabIndex = 69;
            btn_Notas_añadir_linea.Text = "Agregar nueva linea";
            btn_Notas_añadir_linea.UseVisualStyleBackColor = false;
            btn_Notas_añadir_linea.Click += btn_Notas_añadir_linea_Click;
            // 
            // txt_in_info
            // 
            txt_in_info.Font = new Font("Segoe UI", 9.25F);
            txt_in_info.ForeColor = SystemColors.ControlText;
            txt_in_info.Location = new Point(215, 181);
            txt_in_info.Name = "txt_in_info";
            txt_in_info.Size = new Size(141, 24);
            txt_in_info.TabIndex = 68;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(29, 29, 31);
            ClientSize = new Size(1284, 661);
            Controls.Add(grp_contenedor_nota_de_credito);
            Controls.Add(groupBox3);
            Controls.Add(grp_contenedor_contacto);
            Controls.Add(grp_contenedor_direccion);
            Controls.Add(grp_contenedor_cliente);
            ForeColor = SystemColors.HighlightText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            grp_contenedor_cliente.ResumeLayout(false);
            grp_contenedor_cliente.PerformLayout();
            grp_contenedor_direccion.ResumeLayout(false);
            grp_contenedor_direccion.PerformLayout();
            grp_contenedor_contacto.ResumeLayout(false);
            grp_contenedor_contacto.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            grp_contenedor_nota_de_credito.ResumeLayout(false);
            grp_contenedor_nota_de_credito.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtg_Facturas_de_ventas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtg_Nota_Credito).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtg_factura_detalles).EndInit();
            grp_contenedor_lineas_nc.ResumeLayout(false);
            grp_contenedor_lineas_nc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtg_Nota_Credito_lineas).EndInit();
            ((System.ComponentModel.ISupportInitialize)ud_in_cantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)splistarNotasCreditoClientesBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txt_in_direcion_calle;
        private TextBox txt_in_direccion_altura;
        private TextBox txt_in_direccion_localidad;
        private Button btn_cliente_guardar;
        private Button btn_cliente_baja;
        private Button btn_ciente_modificar;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txt_in_direccion_provincia;
        private TextBox txt_in_direccion_pais;
        private TextBox txt_in_direccion_codigo_postal;
        private TextBox txt_in_contacto_nombre;
        private TextBox txt_in_contacto_telefono;
        private TextBox txt_in_contacto_sector;
        private TextBox txt_in_contacto_email;
        private Label label1;
        private Label label2;
        private Label label6;
        private Label label7;
        private TextBox txt_in_cliente_nombre;
        private TextBox txt_in_cliente_razon_social;
        private TextBox txt_in_cliente_dni_cuit;
        private TextBox txt_in_cliente_limite_de_credito;
        private TextBox txt_in_cliente_descuento_general;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private CheckBox chc_in_cliente_activo;
        private GroupBox grp_contenedor_cliente;
        private GroupBox grp_contenedor_direccion;
        private GroupBox grp_contenedor_contacto;
        private GroupBox groupBox3;
        private ComboBox cmb_in_direcciones_guardadas;
        private CheckBox chc_in_seccion_contactos;
        private CheckBox chc_in_seccion_direcciones;
        private CheckBox chc_in_seccion_cliente;
        private RadioButton rdb_in_nueva_direccion;
        private Label label18;
        private Label label20;
        private ComboBox cmb_in_lista_de_clientes;
        private Label lbl_out_cliente_seleccionado;
        private RadioButton rdb_in_nuevo_contacto;
        private ComboBox cmb_in_contactos_guardados;
        private RadioButton rdb_in_nuevo_cliente;
        private Button button1;
        private Button button2;
        private System.Windows.Forms.Timer timer_proceso_nuevo_cliente;
        private Button btn_direccion_eliminar;
        private Button btn_direccion_guardar;
        private Button btn_contacto_eliminar;
        private Button btn_contacto_guardar;
        private RadioButton rdb_in_modificar_cliente;
        private RadioButton rdb_in_modificar_direccion;
        private RadioButton rdb_in_modificar_contacto;
        private GroupBox grp_contenedor_nota_de_credito;
        private DataGridView dtg_Facturas_de_ventas;
        private CheckBox chc_in_seccion_nota_de_credito;
        private DataGridView dtg_Nota_Credito_lineas;
        private Panel panel1;
        private BindingSource splistarNotasCreditoClientesBindingSource;
        private DataGridView dtg_Nota_Credito;
        private Button btn_Notas_nueva;
        private ComboBox cmb_in_producto;
        private Button btn_Notas_eliminar_linea;
        private Button btn_Notas_añadir_linea;
        private TextBox txt_in_info;
        private Button btn_Notas_eliminar;
        private Button btn_Notas_guardar;
        private GroupBox grp_contenedor_lineas_nc;
        private NumericUpDown ud_in_cantidad;
        private System.Windows.Forms.Timer timer1;
        private DataGridView dtg_factura_detalles;
        private Button button3;
        private Label label17;
        private Label label19;
        private Label label21;
    }
}
