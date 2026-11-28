#nullable disable
namespace LogisticaEnvios.Presentacion
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabPrincipal = new System.Windows.Forms.TabControl();
            this.tabRed = new System.Windows.Forms.TabPage();
            this.tabPaqueteria = new System.Windows.Forms.TabPage();
            this.tabBuffers = new System.Windows.Forms.TabPage();
            this.grpNodos = new System.Windows.Forms.GroupBox();
            this.lblNodoNombre = new System.Windows.Forms.Label();
            this.txtNodoNombre = new System.Windows.Forms.TextBox();
            this.lblNodoTipo = new System.Windows.Forms.Label();
            this.cboNodoTipo = new System.Windows.Forms.ComboBox();
            this.btnAgregarNodo = new System.Windows.Forms.Button();
            this.lstNodos = new System.Windows.Forms.ListBox();
            this.grpAristas = new System.Windows.Forms.GroupBox();
            this.lblOrigen = new System.Windows.Forms.Label();
            this.cboOrigen = new System.Windows.Forms.ComboBox();
            this.lblDestino = new System.Windows.Forms.Label();
            this.cboDestino = new System.Windows.Forms.ComboBox();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.nudDistancia = new System.Windows.Forms.NumericUpDown();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.nudTiempo = new System.Windows.Forms.NumericUpDown();
            this.chkBidireccional = new System.Windows.Forms.CheckBox();
            this.btnAgregarArista = new System.Windows.Forms.Button();
            this.lstAristas = new System.Windows.Forms.ListBox();
            this.grpFlota = new System.Windows.Forms.GroupBox();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblTipoVehiculo = new System.Windows.Forms.Label();
            this.cboTipoVehiculo = new System.Windows.Forms.ComboBox();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.nudCapacidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregarVehiculo = new System.Windows.Forms.Button();
            this.lstFlota = new System.Windows.Forms.ListBox();
            this.grpClientes = new System.Windows.Forms.GroupBox();
            this.lblClienteNombre = new System.Windows.Forms.Label();
            this.txtClienteNombre = new System.Windows.Forms.TextBox();
            this.lblClienteTelefono = new System.Windows.Forms.Label();
            this.txtClienteTelefono = new System.Windows.Forms.TextBox();
            this.lblClienteDireccion = new System.Windows.Forms.Label();
            this.txtClienteDireccion = new System.Windows.Forms.TextBox();
            this.lblClienteCP = new System.Windows.Forms.Label();
            this.txtClienteCP = new System.Windows.Forms.TextBox();
            this.btnAgregarCliente = new System.Windows.Forms.Button();
            this.lstClientes = new System.Windows.Forms.ListBox();
            this.grpPedidos = new System.Windows.Forms.GroupBox();
            this.lblClientePedido = new System.Windows.Forms.Label();
            this.cboClientePedido = new System.Windows.Forms.ComboBox();
            this.btnCrearPedido = new System.Windows.Forms.Button();
            this.lstPedidos = new System.Windows.Forms.ListBox();
            this.grpPaquetes = new System.Windows.Forms.GroupBox();
            this.lblPedidoPaquete = new System.Windows.Forms.Label();
            this.cboPedidoPaquete = new System.Windows.Forms.ComboBox();
            this.lblPeso = new System.Windows.Forms.Label();
            this.nudPeso = new System.Windows.Forms.NumericUpDown();
            this.lblCPPaquete = new System.Windows.Forms.Label();
            this.txtPaqueteCP = new System.Windows.Forms.TextBox();
            this.lblPrioridad = new System.Windows.Forms.Label();
            this.cboPrioridad = new System.Windows.Forms.ComboBox();
            this.lblDestinoPaquete = new System.Windows.Forms.Label();
            this.cboDestinoPaquete = new System.Windows.Forms.ComboBox();
            this.btnAgregarPaquete = new System.Windows.Forms.Button();
            this.lstPaquetes = new System.Windows.Forms.ListBox();
            this.grpEstatico = new System.Windows.Forms.GroupBox();
            this.lblCapacidadEstatico = new System.Windows.Forms.Label();
            this.nudCapacidadEstatico = new System.Windows.Forms.NumericUpDown();
            this.btnCrearEstatico = new System.Windows.Forms.Button();
            this.btnEncolarEstatico = new System.Windows.Forms.Button();
            this.btnDesencolarEstatico = new System.Windows.Forms.Button();
            this.lblEstadoEstatico = new System.Windows.Forms.Label();
            this.lstEstatico = new System.Windows.Forms.ListBox();
            this.grpDinamico = new System.Windows.Forms.GroupBox();
            this.btnCrearDinamico = new System.Windows.Forms.Button();
            this.btnEncolarDinamico = new System.Windows.Forms.Button();
            this.btnDesencolarDinamico = new System.Windows.Forms.Button();
            this.lblEstadoDinamico = new System.Windows.Forms.Label();
            this.lstDinamico = new System.Windows.Forms.ListBox();
            this.grpMemoria = new System.Windows.Forms.GroupBox();
            this.btnComparar = new System.Windows.Forms.Button();
            this.txtMemoria = new System.Windows.Forms.TextBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblMensaje = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTiempo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacidadEstatico)).BeginInit();
            this.tabPrincipal.SuspendLayout();
            this.tabRed.SuspendLayout();
            this.tabPaqueteria.SuspendLayout();
            this.tabBuffers.SuspendLayout();
            this.grpNodos.SuspendLayout();
            this.grpAristas.SuspendLayout();
            this.grpFlota.SuspendLayout();
            this.grpClientes.SuspendLayout();
            this.grpPedidos.SuspendLayout();
            this.grpPaquetes.SuspendLayout();
            this.grpEstatico.SuspendLayout();
            this.grpDinamico.SuspendLayout();
            this.grpMemoria.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPrincipal
            // 
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tabPrincipal.SelectedIndex = 0;
            this.tabPrincipal.Size = new System.Drawing.Size(1000, 638);
            this.tabPrincipal.Name = "tabPrincipal";
            this.tabPrincipal.TabIndex = 0;
            this.tabPrincipal.Controls.Add(this.tabRed);
            this.tabPrincipal.Controls.Add(this.tabPaqueteria);
            this.tabPrincipal.Controls.Add(this.tabBuffers);
            // 
            // tabRed
            // 
            this.tabRed.Location = new System.Drawing.Point(4, 24);
            this.tabRed.Padding = new System.Windows.Forms.Padding(3);
            this.tabRed.Size = new System.Drawing.Size(992, 610);
            this.tabRed.Text = "Red logística (Integrante A)";
            this.tabRed.UseVisualStyleBackColor = true;
            this.tabRed.Name = "tabRed";
            this.tabRed.TabIndex = 0;
            this.tabRed.Controls.Add(this.grpNodos);
            this.tabRed.Controls.Add(this.grpAristas);
            this.tabRed.Controls.Add(this.grpFlota);
            // 
            // tabPaqueteria
            // 
            this.tabPaqueteria.Location = new System.Drawing.Point(4, 24);
            this.tabPaqueteria.Padding = new System.Windows.Forms.Padding(3);
            this.tabPaqueteria.Size = new System.Drawing.Size(992, 610);
            this.tabPaqueteria.Text = "Paquetería (Integrante B)";
            this.tabPaqueteria.UseVisualStyleBackColor = true;
            this.tabPaqueteria.Name = "tabPaqueteria";
            this.tabPaqueteria.TabIndex = 1;
            this.tabPaqueteria.Controls.Add(this.grpClientes);
            this.tabPaqueteria.Controls.Add(this.grpPedidos);
            this.tabPaqueteria.Controls.Add(this.grpPaquetes);
            // 
            // tabBuffers
            // 
            this.tabBuffers.Location = new System.Drawing.Point(4, 24);
            this.tabBuffers.Padding = new System.Windows.Forms.Padding(3);
            this.tabBuffers.Size = new System.Drawing.Size(992, 610);
            this.tabBuffers.Text = "Buffers de recepción (Integrante B)";
            this.tabBuffers.UseVisualStyleBackColor = true;
            this.tabBuffers.Name = "tabBuffers";
            this.tabBuffers.TabIndex = 2;
            this.tabBuffers.Controls.Add(this.grpEstatico);
            this.tabBuffers.Controls.Add(this.grpDinamico);
            this.tabBuffers.Controls.Add(this.grpMemoria);
            // 
            // grpNodos
            // 
            this.grpNodos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpNodos.Location = new System.Drawing.Point(10, 10);
            this.grpNodos.Size = new System.Drawing.Size(310, 580);
            this.grpNodos.Text = "Nodos de distribución";
            this.grpNodos.Name = "grpNodos";
            this.grpNodos.TabIndex = 0;
            this.grpNodos.Controls.Add(this.lblNodoNombre);
            this.grpNodos.Controls.Add(this.txtNodoNombre);
            this.grpNodos.Controls.Add(this.lblNodoTipo);
            this.grpNodos.Controls.Add(this.cboNodoTipo);
            this.grpNodos.Controls.Add(this.btnAgregarNodo);
            this.grpNodos.Controls.Add(this.lstNodos);
            // 
            // lblNodoNombre
            // 
            this.lblNodoNombre.AutoSize = true;
            this.lblNodoNombre.Location = new System.Drawing.Point(15, 30);
            this.lblNodoNombre.Text = "Nombre:";
            this.lblNodoNombre.Name = "lblNodoNombre";
            this.lblNodoNombre.TabIndex = 0;
            // 
            // txtNodoNombre
            // 
            this.txtNodoNombre.Location = new System.Drawing.Point(85, 27);
            this.txtNodoNombre.Size = new System.Drawing.Size(210, 23);
            this.txtNodoNombre.Name = "txtNodoNombre";
            this.txtNodoNombre.TabIndex = 1;
            // 
            // lblNodoTipo
            // 
            this.lblNodoTipo.AutoSize = true;
            this.lblNodoTipo.Location = new System.Drawing.Point(15, 62);
            this.lblNodoTipo.Text = "Tipo:";
            this.lblNodoTipo.Name = "lblNodoTipo";
            this.lblNodoTipo.TabIndex = 2;
            // 
            // cboNodoTipo
            // 
            this.cboNodoTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNodoTipo.FormattingEnabled = true;
            this.cboNodoTipo.Location = new System.Drawing.Point(85, 59);
            this.cboNodoTipo.Size = new System.Drawing.Size(210, 23);
            this.cboNodoTipo.Name = "cboNodoTipo";
            this.cboNodoTipo.TabIndex = 3;
            // 
            // btnAgregarNodo
            // 
            this.btnAgregarNodo.Location = new System.Drawing.Point(85, 92);
            this.btnAgregarNodo.Size = new System.Drawing.Size(210, 30);
            this.btnAgregarNodo.Text = "Agregar nodo";
            this.btnAgregarNodo.UseVisualStyleBackColor = true;
            this.btnAgregarNodo.Name = "btnAgregarNodo";
            this.btnAgregarNodo.TabIndex = 4;
            this.btnAgregarNodo.Click += new System.EventHandler(this.btnAgregarNodo_Click);
            // 
            // lstNodos
            // 
            this.lstNodos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstNodos.FormattingEnabled = true;
            this.lstNodos.HorizontalScrollbar = true;
            this.lstNodos.Location = new System.Drawing.Point(15, 135);
            this.lstNodos.Size = new System.Drawing.Size(280, 430);
            this.lstNodos.Name = "lstNodos";
            this.lstNodos.TabIndex = 5;
            // 
            // grpAristas
            // 
            this.grpAristas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpAristas.Location = new System.Drawing.Point(330, 10);
            this.grpAristas.Size = new System.Drawing.Size(310, 580);
            this.grpAristas.Text = "Aristas (conexiones viales)";
            this.grpAristas.Name = "grpAristas";
            this.grpAristas.TabIndex = 1;
            this.grpAristas.Controls.Add(this.lblOrigen);
            this.grpAristas.Controls.Add(this.cboOrigen);
            this.grpAristas.Controls.Add(this.lblDestino);
            this.grpAristas.Controls.Add(this.cboDestino);
            this.grpAristas.Controls.Add(this.lblDistancia);
            this.grpAristas.Controls.Add(this.nudDistancia);
            this.grpAristas.Controls.Add(this.lblTiempo);
            this.grpAristas.Controls.Add(this.nudTiempo);
            this.grpAristas.Controls.Add(this.chkBidireccional);
            this.grpAristas.Controls.Add(this.btnAgregarArista);
            this.grpAristas.Controls.Add(this.lstAristas);
            // 
            // lblOrigen
            // 
            this.lblOrigen.AutoSize = true;
            this.lblOrigen.Location = new System.Drawing.Point(15, 30);
            this.lblOrigen.Text = "Origen:";
            this.lblOrigen.Name = "lblOrigen";
            this.lblOrigen.TabIndex = 0;
            // 
            // cboOrigen
            // 
            this.cboOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrigen.FormattingEnabled = true;
            this.cboOrigen.Location = new System.Drawing.Point(110, 27);
            this.cboOrigen.Size = new System.Drawing.Size(185, 23);
            this.cboOrigen.Name = "cboOrigen";
            this.cboOrigen.TabIndex = 1;
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(15, 62);
            this.lblDestino.Text = "Destino:";
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.TabIndex = 2;
            // 
            // cboDestino
            // 
            this.cboDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDestino.FormattingEnabled = true;
            this.cboDestino.Location = new System.Drawing.Point(110, 59);
            this.cboDestino.Size = new System.Drawing.Size(185, 23);
            this.cboDestino.Name = "cboDestino";
            this.cboDestino.TabIndex = 3;
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Location = new System.Drawing.Point(15, 94);
            this.lblDistancia.Text = "Distancia (km):";
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.TabIndex = 4;
            // 
            // nudDistancia
            // 
            this.nudDistancia.Location = new System.Drawing.Point(110, 91);
            this.nudDistancia.Size = new System.Drawing.Size(100, 23);
            this.nudDistancia.DecimalPlaces = 1;
            this.nudDistancia.Increment = new decimal(new int[] {5, 0, 0, 65536});
            this.nudDistancia.Maximum = new decimal(new int[] {50000, 0, 0, 65536});
            this.nudDistancia.Minimum = new decimal(new int[] {1, 0, 0, 65536});
            this.nudDistancia.Value = new decimal(new int[] {100, 0, 0, 65536});
            this.nudDistancia.Name = "nudDistancia";
            this.nudDistancia.TabIndex = 5;
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(15, 126);
            this.lblTiempo.Text = "Tiempo (min):";
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.TabIndex = 6;
            // 
            // nudTiempo
            // 
            this.nudTiempo.Location = new System.Drawing.Point(110, 123);
            this.nudTiempo.Size = new System.Drawing.Size(100, 23);
            this.nudTiempo.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.nudTiempo.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.nudTiempo.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudTiempo.Value = new decimal(new int[] {15, 0, 0, 0});
            this.nudTiempo.Name = "nudTiempo";
            this.nudTiempo.TabIndex = 7;
            // 
            // chkBidireccional
            // 
            this.chkBidireccional.AutoSize = true;
            this.chkBidireccional.Checked = true;
            this.chkBidireccional.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBidireccional.Location = new System.Drawing.Point(15, 158);
            this.chkBidireccional.Size = new System.Drawing.Size(190, 19);
            this.chkBidireccional.Text = "Conexión en ambos sentidos";
            this.chkBidireccional.UseVisualStyleBackColor = true;
            this.chkBidireccional.Name = "chkBidireccional";
            this.chkBidireccional.TabIndex = 8;
            // 
            // btnAgregarArista
            // 
            this.btnAgregarArista.Location = new System.Drawing.Point(85, 188);
            this.btnAgregarArista.Size = new System.Drawing.Size(210, 30);
            this.btnAgregarArista.Text = "Agregar arista";
            this.btnAgregarArista.UseVisualStyleBackColor = true;
            this.btnAgregarArista.Name = "btnAgregarArista";
            this.btnAgregarArista.TabIndex = 9;
            this.btnAgregarArista.Click += new System.EventHandler(this.btnAgregarArista_Click);
            // 
            // lstAristas
            // 
            this.lstAristas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstAristas.FormattingEnabled = true;
            this.lstAristas.HorizontalScrollbar = true;
            this.lstAristas.Location = new System.Drawing.Point(15, 230);
            this.lstAristas.Size = new System.Drawing.Size(280, 335);
            this.lstAristas.Name = "lstAristas";
            this.lstAristas.TabIndex = 10;
            // 
            // grpFlota
            // 
            this.grpFlota.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpFlota.Location = new System.Drawing.Point(650, 10);
            this.grpFlota.Size = new System.Drawing.Size(310, 580);
            this.grpFlota.Text = "Flota vehicular";
            this.grpFlota.Name = "grpFlota";
            this.grpFlota.TabIndex = 2;
            this.grpFlota.Controls.Add(this.lblPlaca);
            this.grpFlota.Controls.Add(this.txtPlaca);
            this.grpFlota.Controls.Add(this.lblTipoVehiculo);
            this.grpFlota.Controls.Add(this.cboTipoVehiculo);
            this.grpFlota.Controls.Add(this.lblCapacidad);
            this.grpFlota.Controls.Add(this.nudCapacidad);
            this.grpFlota.Controls.Add(this.btnAgregarVehiculo);
            this.grpFlota.Controls.Add(this.lstFlota);
            // 
            // lblPlaca
            // 
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Location = new System.Drawing.Point(15, 30);
            this.lblPlaca.Text = "Placa:";
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.TabIndex = 0;
            // 
            // txtPlaca
            // 
            this.txtPlaca.Location = new System.Drawing.Point(110, 27);
            this.txtPlaca.Size = new System.Drawing.Size(185, 23);
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.TabIndex = 1;
            // 
            // lblTipoVehiculo
            // 
            this.lblTipoVehiculo.AutoSize = true;
            this.lblTipoVehiculo.Location = new System.Drawing.Point(15, 62);
            this.lblTipoVehiculo.Text = "Tipo:";
            this.lblTipoVehiculo.Name = "lblTipoVehiculo";
            this.lblTipoVehiculo.TabIndex = 2;
            // 
            // cboTipoVehiculo
            // 
            this.cboTipoVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoVehiculo.FormattingEnabled = true;
            this.cboTipoVehiculo.Location = new System.Drawing.Point(110, 59);
            this.cboTipoVehiculo.Size = new System.Drawing.Size(185, 23);
            this.cboTipoVehiculo.Name = "cboTipoVehiculo";
            this.cboTipoVehiculo.TabIndex = 3;
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.Location = new System.Drawing.Point(15, 94);
            this.lblCapacidad.Text = "Capacidad (kg):";
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.TabIndex = 4;
            // 
            // nudCapacidad
            // 
            this.nudCapacidad.Location = new System.Drawing.Point(110, 91);
            this.nudCapacidad.Size = new System.Drawing.Size(100, 23);
            this.nudCapacidad.Increment = new decimal(new int[] {50, 0, 0, 0});
            this.nudCapacidad.Maximum = new decimal(new int[] {20000, 0, 0, 0});
            this.nudCapacidad.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudCapacidad.Value = new decimal(new int[] {500, 0, 0, 0});
            this.nudCapacidad.Name = "nudCapacidad";
            this.nudCapacidad.TabIndex = 5;
            // 
            // btnAgregarVehiculo
            // 
            this.btnAgregarVehiculo.Location = new System.Drawing.Point(85, 128);
            this.btnAgregarVehiculo.Size = new System.Drawing.Size(210, 30);
            this.btnAgregarVehiculo.Text = "Registrar vehículo";
            this.btnAgregarVehiculo.UseVisualStyleBackColor = true;
            this.btnAgregarVehiculo.Name = "btnAgregarVehiculo";
            this.btnAgregarVehiculo.TabIndex = 6;
            this.btnAgregarVehiculo.Click += new System.EventHandler(this.btnAgregarVehiculo_Click);
            // 
            // lstFlota
            // 
            this.lstFlota.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstFlota.FormattingEnabled = true;
            this.lstFlota.HorizontalScrollbar = true;
            this.lstFlota.Location = new System.Drawing.Point(15, 170);
            this.lstFlota.Size = new System.Drawing.Size(280, 395);
            this.lstFlota.Name = "lstFlota";
            this.lstFlota.TabIndex = 7;
            // 
            // grpClientes
            // 
            this.grpClientes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpClientes.Location = new System.Drawing.Point(10, 10);
            this.grpClientes.Size = new System.Drawing.Size(310, 580);
            this.grpClientes.Text = "Clientes";
            this.grpClientes.Name = "grpClientes";
            this.grpClientes.TabIndex = 0;
            this.grpClientes.Controls.Add(this.lblClienteNombre);
            this.grpClientes.Controls.Add(this.txtClienteNombre);
            this.grpClientes.Controls.Add(this.lblClienteTelefono);
            this.grpClientes.Controls.Add(this.txtClienteTelefono);
            this.grpClientes.Controls.Add(this.lblClienteDireccion);
            this.grpClientes.Controls.Add(this.txtClienteDireccion);
            this.grpClientes.Controls.Add(this.lblClienteCP);
            this.grpClientes.Controls.Add(this.txtClienteCP);
            this.grpClientes.Controls.Add(this.btnAgregarCliente);
            this.grpClientes.Controls.Add(this.lstClientes);
            // 
            // lblClienteNombre
            // 
            this.lblClienteNombre.AutoSize = true;
            this.lblClienteNombre.Location = new System.Drawing.Point(15, 30);
            this.lblClienteNombre.Text = "Nombre:";
            this.lblClienteNombre.Name = "lblClienteNombre";
            this.lblClienteNombre.TabIndex = 0;
            // 
            // txtClienteNombre
            // 
            this.txtClienteNombre.Location = new System.Drawing.Point(100, 27);
            this.txtClienteNombre.Size = new System.Drawing.Size(195, 23);
            this.txtClienteNombre.Name = "txtClienteNombre";
            this.txtClienteNombre.TabIndex = 1;
            // 
            // lblClienteTelefono
            // 
            this.lblClienteTelefono.AutoSize = true;
            this.lblClienteTelefono.Location = new System.Drawing.Point(15, 62);
            this.lblClienteTelefono.Text = "Teléfono:";
            this.lblClienteTelefono.Name = "lblClienteTelefono";
            this.lblClienteTelefono.TabIndex = 2;
            // 
            // txtClienteTelefono
            // 
            this.txtClienteTelefono.Location = new System.Drawing.Point(100, 59);
            this.txtClienteTelefono.Size = new System.Drawing.Size(195, 23);
            this.txtClienteTelefono.Name = "txtClienteTelefono";
            this.txtClienteTelefono.TabIndex = 3;
            // 
            // lblClienteDireccion
            // 
            this.lblClienteDireccion.AutoSize = true;
            this.lblClienteDireccion.Location = new System.Drawing.Point(15, 94);
            this.lblClienteDireccion.Text = "Dirección:";
            this.lblClienteDireccion.Name = "lblClienteDireccion";
            this.lblClienteDireccion.TabIndex = 4;
            // 
            // txtClienteDireccion
            // 
            this.txtClienteDireccion.Location = new System.Drawing.Point(100, 91);
            this.txtClienteDireccion.Size = new System.Drawing.Size(195, 23);
            this.txtClienteDireccion.Name = "txtClienteDireccion";
            this.txtClienteDireccion.TabIndex = 5;
            // 
            // lblClienteCP
            // 
            this.lblClienteCP.AutoSize = true;
            this.lblClienteCP.Location = new System.Drawing.Point(15, 126);
            this.lblClienteCP.Text = "C.P.:";
            this.lblClienteCP.Name = "lblClienteCP";
            this.lblClienteCP.TabIndex = 6;
            // 
            // txtClienteCP
            // 
            this.txtClienteCP.Location = new System.Drawing.Point(100, 123);
            this.txtClienteCP.Size = new System.Drawing.Size(100, 23);
            this.txtClienteCP.MaxLength = 5;
            this.txtClienteCP.Name = "txtClienteCP";
            this.txtClienteCP.TabIndex = 7;
            // 
            // btnAgregarCliente
            // 
            this.btnAgregarCliente.Location = new System.Drawing.Point(100, 156);
            this.btnAgregarCliente.Size = new System.Drawing.Size(195, 30);
            this.btnAgregarCliente.Text = "Registrar cliente";
            this.btnAgregarCliente.UseVisualStyleBackColor = true;
            this.btnAgregarCliente.Name = "btnAgregarCliente";
            this.btnAgregarCliente.TabIndex = 8;
            this.btnAgregarCliente.Click += new System.EventHandler(this.btnAgregarCliente_Click);
            // 
            // lstClientes
            // 
            this.lstClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstClientes.FormattingEnabled = true;
            this.lstClientes.HorizontalScrollbar = true;
            this.lstClientes.Location = new System.Drawing.Point(15, 200);
            this.lstClientes.Size = new System.Drawing.Size(280, 365);
            this.lstClientes.Name = "lstClientes";
            this.lstClientes.TabIndex = 9;
            // 
            // grpPedidos
            // 
            this.grpPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpPedidos.Location = new System.Drawing.Point(330, 10);
            this.grpPedidos.Size = new System.Drawing.Size(310, 580);
            this.grpPedidos.Text = "Pedidos";
            this.grpPedidos.Name = "grpPedidos";
            this.grpPedidos.TabIndex = 1;
            this.grpPedidos.Controls.Add(this.lblClientePedido);
            this.grpPedidos.Controls.Add(this.cboClientePedido);
            this.grpPedidos.Controls.Add(this.btnCrearPedido);
            this.grpPedidos.Controls.Add(this.lstPedidos);
            // 
            // lblClientePedido
            // 
            this.lblClientePedido.AutoSize = true;
            this.lblClientePedido.Location = new System.Drawing.Point(15, 30);
            this.lblClientePedido.Text = "Cliente:";
            this.lblClientePedido.Name = "lblClientePedido";
            this.lblClientePedido.TabIndex = 0;
            // 
            // cboClientePedido
            // 
            this.cboClientePedido.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClientePedido.FormattingEnabled = true;
            this.cboClientePedido.Location = new System.Drawing.Point(80, 27);
            this.cboClientePedido.Size = new System.Drawing.Size(215, 23);
            this.cboClientePedido.Name = "cboClientePedido";
            this.cboClientePedido.TabIndex = 1;
            // 
            // btnCrearPedido
            // 
            this.btnCrearPedido.Location = new System.Drawing.Point(80, 60);
            this.btnCrearPedido.Size = new System.Drawing.Size(215, 30);
            this.btnCrearPedido.Text = "Crear pedido";
            this.btnCrearPedido.UseVisualStyleBackColor = true;
            this.btnCrearPedido.Name = "btnCrearPedido";
            this.btnCrearPedido.TabIndex = 2;
            this.btnCrearPedido.Click += new System.EventHandler(this.btnCrearPedido_Click);
            // 
            // lstPedidos
            // 
            this.lstPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPedidos.FormattingEnabled = true;
            this.lstPedidos.HorizontalScrollbar = true;
            this.lstPedidos.Location = new System.Drawing.Point(15, 105);
            this.lstPedidos.Size = new System.Drawing.Size(280, 460);
            this.lstPedidos.Name = "lstPedidos";
            this.lstPedidos.TabIndex = 3;
            // 
            // grpPaquetes
            // 
            this.grpPaquetes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpPaquetes.Location = new System.Drawing.Point(650, 10);
            this.grpPaquetes.Size = new System.Drawing.Size(310, 580);
            this.grpPaquetes.Text = "Paquetes del pedido";
            this.grpPaquetes.Name = "grpPaquetes";
            this.grpPaquetes.TabIndex = 2;
            this.grpPaquetes.Controls.Add(this.lblPedidoPaquete);
            this.grpPaquetes.Controls.Add(this.cboPedidoPaquete);
            this.grpPaquetes.Controls.Add(this.lblPeso);
            this.grpPaquetes.Controls.Add(this.nudPeso);
            this.grpPaquetes.Controls.Add(this.lblCPPaquete);
            this.grpPaquetes.Controls.Add(this.txtPaqueteCP);
            this.grpPaquetes.Controls.Add(this.lblPrioridad);
            this.grpPaquetes.Controls.Add(this.cboPrioridad);
            this.grpPaquetes.Controls.Add(this.lblDestinoPaquete);
            this.grpPaquetes.Controls.Add(this.cboDestinoPaquete);
            this.grpPaquetes.Controls.Add(this.btnAgregarPaquete);
            this.grpPaquetes.Controls.Add(this.lstPaquetes);
            // 
            // lblPedidoPaquete
            // 
            this.lblPedidoPaquete.AutoSize = true;
            this.lblPedidoPaquete.Location = new System.Drawing.Point(15, 30);
            this.lblPedidoPaquete.Text = "Pedido:";
            this.lblPedidoPaquete.Name = "lblPedidoPaquete";
            this.lblPedidoPaquete.TabIndex = 0;
            // 
            // cboPedidoPaquete
            // 
            this.cboPedidoPaquete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPedidoPaquete.FormattingEnabled = true;
            this.cboPedidoPaquete.Location = new System.Drawing.Point(105, 27);
            this.cboPedidoPaquete.Size = new System.Drawing.Size(190, 23);
            this.cboPedidoPaquete.Name = "cboPedidoPaquete";
            this.cboPedidoPaquete.TabIndex = 1;
            this.cboPedidoPaquete.SelectedIndexChanged += new System.EventHandler(this.cboPedidoPaquete_SelectedIndexChanged);
            // 
            // lblPeso
            // 
            this.lblPeso.AutoSize = true;
            this.lblPeso.Location = new System.Drawing.Point(15, 62);
            this.lblPeso.Text = "Peso (kg):";
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.TabIndex = 2;
            // 
            // nudPeso
            // 
            this.nudPeso.Location = new System.Drawing.Point(105, 59);
            this.nudPeso.Size = new System.Drawing.Size(100, 23);
            this.nudPeso.DecimalPlaces = 1;
            this.nudPeso.Increment = new decimal(new int[] {5, 0, 0, 65536});
            this.nudPeso.Maximum = new decimal(new int[] {10000, 0, 0, 65536});
            this.nudPeso.Minimum = new decimal(new int[] {1, 0, 0, 65536});
            this.nudPeso.Value = new decimal(new int[] {10, 0, 0, 65536});
            this.nudPeso.Name = "nudPeso";
            this.nudPeso.TabIndex = 3;
            // 
            // lblCPPaquete
            // 
            this.lblCPPaquete.AutoSize = true;
            this.lblCPPaquete.Location = new System.Drawing.Point(15, 94);
            this.lblCPPaquete.Text = "C.P. destino:";
            this.lblCPPaquete.Name = "lblCPPaquete";
            this.lblCPPaquete.TabIndex = 4;
            // 
            // txtPaqueteCP
            // 
            this.txtPaqueteCP.Location = new System.Drawing.Point(105, 91);
            this.txtPaqueteCP.Size = new System.Drawing.Size(100, 23);
            this.txtPaqueteCP.MaxLength = 5;
            this.txtPaqueteCP.Name = "txtPaqueteCP";
            this.txtPaqueteCP.TabIndex = 5;
            // 
            // lblPrioridad
            // 
            this.lblPrioridad.AutoSize = true;
            this.lblPrioridad.Location = new System.Drawing.Point(15, 126);
            this.lblPrioridad.Text = "Prioridad:";
            this.lblPrioridad.Name = "lblPrioridad";
            this.lblPrioridad.TabIndex = 6;
            // 
            // cboPrioridad
            // 
            this.cboPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrioridad.FormattingEnabled = true;
            this.cboPrioridad.Location = new System.Drawing.Point(105, 123);
            this.cboPrioridad.Size = new System.Drawing.Size(190, 23);
            this.cboPrioridad.Name = "cboPrioridad";
            this.cboPrioridad.TabIndex = 7;
            // 
            // lblDestinoPaquete
            // 
            this.lblDestinoPaquete.AutoSize = true;
            this.lblDestinoPaquete.Location = new System.Drawing.Point(15, 158);
            this.lblDestinoPaquete.Text = "Nodo destino:";
            this.lblDestinoPaquete.Name = "lblDestinoPaquete";
            this.lblDestinoPaquete.TabIndex = 8;
            // 
            // cboDestinoPaquete
            // 
            this.cboDestinoPaquete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDestinoPaquete.FormattingEnabled = true;
            this.cboDestinoPaquete.Location = new System.Drawing.Point(105, 155);
            this.cboDestinoPaquete.Size = new System.Drawing.Size(190, 23);
            this.cboDestinoPaquete.Name = "cboDestinoPaquete";
            this.cboDestinoPaquete.TabIndex = 9;
            // 
            // btnAgregarPaquete
            // 
            this.btnAgregarPaquete.Location = new System.Drawing.Point(105, 188);
            this.btnAgregarPaquete.Size = new System.Drawing.Size(190, 30);
            this.btnAgregarPaquete.Text = "Agregar paquete";
            this.btnAgregarPaquete.UseVisualStyleBackColor = true;
            this.btnAgregarPaquete.Name = "btnAgregarPaquete";
            this.btnAgregarPaquete.TabIndex = 10;
            this.btnAgregarPaquete.Click += new System.EventHandler(this.btnAgregarPaquete_Click);
            // 
            // lstPaquetes
            // 
            this.lstPaquetes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPaquetes.FormattingEnabled = true;
            this.lstPaquetes.HorizontalScrollbar = true;
            this.lstPaquetes.Location = new System.Drawing.Point(15, 232);
            this.lstPaquetes.Size = new System.Drawing.Size(280, 333);
            this.lstPaquetes.Name = "lstPaquetes";
            this.lstPaquetes.TabIndex = 11;
            // 
            // grpEstatico
            // 
            this.grpEstatico.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpEstatico.Location = new System.Drawing.Point(10, 10);
            this.grpEstatico.Size = new System.Drawing.Size(470, 330);
            this.grpEstatico.Text = "Buffer estático (arreglo circular)";
            this.grpEstatico.Name = "grpEstatico";
            this.grpEstatico.TabIndex = 0;
            this.grpEstatico.Controls.Add(this.lblCapacidadEstatico);
            this.grpEstatico.Controls.Add(this.nudCapacidadEstatico);
            this.grpEstatico.Controls.Add(this.btnCrearEstatico);
            this.grpEstatico.Controls.Add(this.btnEncolarEstatico);
            this.grpEstatico.Controls.Add(this.btnDesencolarEstatico);
            this.grpEstatico.Controls.Add(this.lblEstadoEstatico);
            this.grpEstatico.Controls.Add(this.lstEstatico);
            // 
            // lblCapacidadEstatico
            // 
            this.lblCapacidadEstatico.AutoSize = true;
            this.lblCapacidadEstatico.Location = new System.Drawing.Point(15, 30);
            this.lblCapacidadEstatico.Text = "Capacidad:";
            this.lblCapacidadEstatico.Name = "lblCapacidadEstatico";
            this.lblCapacidadEstatico.TabIndex = 0;
            // 
            // nudCapacidadEstatico
            // 
            this.nudCapacidadEstatico.Location = new System.Drawing.Point(90, 27);
            this.nudCapacidadEstatico.Size = new System.Drawing.Size(80, 23);
            this.nudCapacidadEstatico.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.nudCapacidadEstatico.Maximum = new decimal(new int[] {1000, 0, 0, 0});
            this.nudCapacidadEstatico.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudCapacidadEstatico.Value = new decimal(new int[] {5, 0, 0, 0});
            this.nudCapacidadEstatico.Name = "nudCapacidadEstatico";
            this.nudCapacidadEstatico.TabIndex = 1;
            // 
            // btnCrearEstatico
            // 
            this.btnCrearEstatico.Location = new System.Drawing.Point(185, 24);
            this.btnCrearEstatico.Size = new System.Drawing.Size(120, 28);
            this.btnCrearEstatico.Text = "Crear buffer";
            this.btnCrearEstatico.UseVisualStyleBackColor = true;
            this.btnCrearEstatico.Name = "btnCrearEstatico";
            this.btnCrearEstatico.TabIndex = 2;
            this.btnCrearEstatico.Click += new System.EventHandler(this.btnCrearEstatico_Click);
            // 
            // btnEncolarEstatico
            // 
            this.btnEncolarEstatico.Location = new System.Drawing.Point(15, 62);
            this.btnEncolarEstatico.Size = new System.Drawing.Size(140, 28);
            this.btnEncolarEstatico.Text = "Recibir paquete";
            this.btnEncolarEstatico.UseVisualStyleBackColor = true;
            this.btnEncolarEstatico.Name = "btnEncolarEstatico";
            this.btnEncolarEstatico.TabIndex = 3;
            this.btnEncolarEstatico.Click += new System.EventHandler(this.btnEncolarEstatico_Click);
            // 
            // btnDesencolarEstatico
            // 
            this.btnDesencolarEstatico.Location = new System.Drawing.Point(165, 62);
            this.btnDesencolarEstatico.Size = new System.Drawing.Size(140, 28);
            this.btnDesencolarEstatico.Text = "Despachar frente";
            this.btnDesencolarEstatico.UseVisualStyleBackColor = true;
            this.btnDesencolarEstatico.Name = "btnDesencolarEstatico";
            this.btnDesencolarEstatico.TabIndex = 4;
            this.btnDesencolarEstatico.Click += new System.EventHandler(this.btnDesencolarEstatico_Click);
            // 
            // lblEstadoEstatico
            // 
            this.lblEstadoEstatico.Location = new System.Drawing.Point(15, 98);
            this.lblEstadoEstatico.Size = new System.Drawing.Size(440, 20);
            this.lblEstadoEstatico.Text = "Sin crear";
            this.lblEstadoEstatico.Name = "lblEstadoEstatico";
            this.lblEstadoEstatico.TabIndex = 5;
            // 
            // lstEstatico
            // 
            this.lstEstatico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstEstatico.FormattingEnabled = true;
            this.lstEstatico.HorizontalScrollbar = true;
            this.lstEstatico.Location = new System.Drawing.Point(15, 125);
            this.lstEstatico.Size = new System.Drawing.Size(440, 190);
            this.lstEstatico.Name = "lstEstatico";
            this.lstEstatico.TabIndex = 6;
            // 
            // grpDinamico
            // 
            this.grpDinamico.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpDinamico.Location = new System.Drawing.Point(490, 10);
            this.grpDinamico.Size = new System.Drawing.Size(470, 330);
            this.grpDinamico.Text = "Buffer dinámico (nodos enlazados)";
            this.grpDinamico.Name = "grpDinamico";
            this.grpDinamico.TabIndex = 1;
            this.grpDinamico.Controls.Add(this.btnCrearDinamico);
            this.grpDinamico.Controls.Add(this.btnEncolarDinamico);
            this.grpDinamico.Controls.Add(this.btnDesencolarDinamico);
            this.grpDinamico.Controls.Add(this.lblEstadoDinamico);
            this.grpDinamico.Controls.Add(this.lstDinamico);
            // 
            // btnCrearDinamico
            // 
            this.btnCrearDinamico.Location = new System.Drawing.Point(15, 24);
            this.btnCrearDinamico.Size = new System.Drawing.Size(120, 28);
            this.btnCrearDinamico.Text = "Crear buffer";
            this.btnCrearDinamico.UseVisualStyleBackColor = true;
            this.btnCrearDinamico.Name = "btnCrearDinamico";
            this.btnCrearDinamico.TabIndex = 0;
            this.btnCrearDinamico.Click += new System.EventHandler(this.btnCrearDinamico_Click);
            // 
            // btnEncolarDinamico
            // 
            this.btnEncolarDinamico.Location = new System.Drawing.Point(15, 62);
            this.btnEncolarDinamico.Size = new System.Drawing.Size(140, 28);
            this.btnEncolarDinamico.Text = "Recibir paquete";
            this.btnEncolarDinamico.UseVisualStyleBackColor = true;
            this.btnEncolarDinamico.Name = "btnEncolarDinamico";
            this.btnEncolarDinamico.TabIndex = 1;
            this.btnEncolarDinamico.Click += new System.EventHandler(this.btnEncolarDinamico_Click);
            // 
            // btnDesencolarDinamico
            // 
            this.btnDesencolarDinamico.Location = new System.Drawing.Point(165, 62);
            this.btnDesencolarDinamico.Size = new System.Drawing.Size(140, 28);
            this.btnDesencolarDinamico.Text = "Despachar frente";
            this.btnDesencolarDinamico.UseVisualStyleBackColor = true;
            this.btnDesencolarDinamico.Name = "btnDesencolarDinamico";
            this.btnDesencolarDinamico.TabIndex = 2;
            this.btnDesencolarDinamico.Click += new System.EventHandler(this.btnDesencolarDinamico_Click);
            // 
            // lblEstadoDinamico
            // 
            this.lblEstadoDinamico.Location = new System.Drawing.Point(15, 98);
            this.lblEstadoDinamico.Size = new System.Drawing.Size(440, 20);
            this.lblEstadoDinamico.Text = "Sin crear";
            this.lblEstadoDinamico.Name = "lblEstadoDinamico";
            this.lblEstadoDinamico.TabIndex = 3;
            // 
            // lstDinamico
            // 
            this.lstDinamico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstDinamico.FormattingEnabled = true;
            this.lstDinamico.HorizontalScrollbar = true;
            this.lstDinamico.Location = new System.Drawing.Point(15, 125);
            this.lstDinamico.Size = new System.Drawing.Size(440, 190);
            this.lstDinamico.Name = "lstDinamico";
            this.lstDinamico.TabIndex = 4;
            // 
            // grpMemoria
            // 
            this.grpMemoria.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpMemoria.Location = new System.Drawing.Point(10, 350);
            this.grpMemoria.Size = new System.Drawing.Size(950, 240);
            this.grpMemoria.Text = "Justificación del consumo de memoria principal";
            this.grpMemoria.Name = "grpMemoria";
            this.grpMemoria.TabIndex = 2;
            this.grpMemoria.Controls.Add(this.btnComparar);
            this.grpMemoria.Controls.Add(this.txtMemoria);
            // 
            // btnComparar
            // 
            this.btnComparar.Location = new System.Drawing.Point(15, 25);
            this.btnComparar.Size = new System.Drawing.Size(260, 28);
            this.btnComparar.Text = "Calcular comparación de memoria";
            this.btnComparar.UseVisualStyleBackColor = true;
            this.btnComparar.Name = "btnComparar";
            this.btnComparar.TabIndex = 0;
            this.btnComparar.Click += new System.EventHandler(this.btnComparar_Click);
            // 
            // txtMemoria
            // 
            this.txtMemoria.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMemoria.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMemoria.Location = new System.Drawing.Point(15, 60);
            this.txtMemoria.Multiline = true;
            this.txtMemoria.ReadOnly = true;
            this.txtMemoria.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMemoria.Size = new System.Drawing.Size(920, 165);
            this.txtMemoria.Name = "txtMemoria";
            this.txtMemoria.TabIndex = 1;
            // 
            // statusStrip
            // 
            this.statusStrip.Location = new System.Drawing.Point(0, 638);
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.Text = "statusStrip";
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblMensaje});
            // 
            // lblMensaje
            // 
            this.lblMensaje.Size = new System.Drawing.Size(36, 17);
            this.lblMensaje.Text = "Listo";
            this.lblMensaje.Name = "lblMensaje";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 660);
            this.Controls.Add(this.tabPrincipal);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(1016, 699);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión Logística y Ruteo Dinámico de Envíos - Fase 2";
            ((System.ComponentModel.ISupportInitialize)(this.nudDistancia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTiempo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeso)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacidadEstatico)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.grpMemoria.ResumeLayout(false);
            this.grpDinamico.ResumeLayout(false);
            this.grpEstatico.ResumeLayout(false);
            this.grpPaquetes.ResumeLayout(false);
            this.grpPedidos.ResumeLayout(false);
            this.grpClientes.ResumeLayout(false);
            this.grpFlota.ResumeLayout(false);
            this.grpAristas.ResumeLayout(false);
            this.grpNodos.ResumeLayout(false);
            this.tabBuffers.ResumeLayout(false);
            this.tabPaqueteria.ResumeLayout(false);
            this.tabRed.ResumeLayout(false);
            this.tabPrincipal.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabRed;
        private System.Windows.Forms.TabPage tabPaqueteria;
        private System.Windows.Forms.TabPage tabBuffers;
        private System.Windows.Forms.GroupBox grpNodos;
        private System.Windows.Forms.Label lblNodoNombre;
        private System.Windows.Forms.TextBox txtNodoNombre;
        private System.Windows.Forms.Label lblNodoTipo;
        private System.Windows.Forms.ComboBox cboNodoTipo;
        private System.Windows.Forms.Button btnAgregarNodo;
        private System.Windows.Forms.ListBox lstNodos;
        private System.Windows.Forms.GroupBox grpAristas;
        private System.Windows.Forms.Label lblOrigen;
        private System.Windows.Forms.ComboBox cboOrigen;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.ComboBox cboDestino;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.NumericUpDown nudDistancia;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.NumericUpDown nudTiempo;
        private System.Windows.Forms.CheckBox chkBidireccional;
        private System.Windows.Forms.Button btnAgregarArista;
        private System.Windows.Forms.ListBox lstAristas;
        private System.Windows.Forms.GroupBox grpFlota;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label lblTipoVehiculo;
        private System.Windows.Forms.ComboBox cboTipoVehiculo;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.NumericUpDown nudCapacidad;
        private System.Windows.Forms.Button btnAgregarVehiculo;
        private System.Windows.Forms.ListBox lstFlota;
        private System.Windows.Forms.GroupBox grpClientes;
        private System.Windows.Forms.Label lblClienteNombre;
        private System.Windows.Forms.TextBox txtClienteNombre;
        private System.Windows.Forms.Label lblClienteTelefono;
        private System.Windows.Forms.TextBox txtClienteTelefono;
        private System.Windows.Forms.Label lblClienteDireccion;
        private System.Windows.Forms.TextBox txtClienteDireccion;
        private System.Windows.Forms.Label lblClienteCP;
        private System.Windows.Forms.TextBox txtClienteCP;
        private System.Windows.Forms.Button btnAgregarCliente;
        private System.Windows.Forms.ListBox lstClientes;
        private System.Windows.Forms.GroupBox grpPedidos;
        private System.Windows.Forms.Label lblClientePedido;
        private System.Windows.Forms.ComboBox cboClientePedido;
        private System.Windows.Forms.Button btnCrearPedido;
        private System.Windows.Forms.ListBox lstPedidos;
        private System.Windows.Forms.GroupBox grpPaquetes;
        private System.Windows.Forms.Label lblPedidoPaquete;
        private System.Windows.Forms.ComboBox cboPedidoPaquete;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.NumericUpDown nudPeso;
        private System.Windows.Forms.Label lblCPPaquete;
        private System.Windows.Forms.TextBox txtPaqueteCP;
        private System.Windows.Forms.Label lblPrioridad;
        private System.Windows.Forms.ComboBox cboPrioridad;
        private System.Windows.Forms.Label lblDestinoPaquete;
        private System.Windows.Forms.ComboBox cboDestinoPaquete;
        private System.Windows.Forms.Button btnAgregarPaquete;
        private System.Windows.Forms.ListBox lstPaquetes;
        private System.Windows.Forms.GroupBox grpEstatico;
        private System.Windows.Forms.Label lblCapacidadEstatico;
        private System.Windows.Forms.NumericUpDown nudCapacidadEstatico;
        private System.Windows.Forms.Button btnCrearEstatico;
        private System.Windows.Forms.Button btnEncolarEstatico;
        private System.Windows.Forms.Button btnDesencolarEstatico;
        private System.Windows.Forms.Label lblEstadoEstatico;
        private System.Windows.Forms.ListBox lstEstatico;
        private System.Windows.Forms.GroupBox grpDinamico;
        private System.Windows.Forms.Button btnCrearDinamico;
        private System.Windows.Forms.Button btnEncolarDinamico;
        private System.Windows.Forms.Button btnDesencolarDinamico;
        private System.Windows.Forms.Label lblEstadoDinamico;
        private System.Windows.Forms.ListBox lstDinamico;
        private System.Windows.Forms.GroupBox grpMemoria;
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.TextBox txtMemoria;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblMensaje;
    }
}
