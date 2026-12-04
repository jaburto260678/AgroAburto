namespace AgroAburto.Presentacion
{
    partial class FrmVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentas));
            pnlEncabezado = new Panel();
            lblUsuario = new Label();
            lblTitulo = new Label();
            gbDatosVenta = new GroupBox();
            dtpFechaVenta = new DateTimePicker();
            lblNumeroVenta = new Label();
            txtNumeroVenta = new TextBox();
            lblFechaVenta = new Label();
            gbCliente = new GroupBox();
            txtTelefonoCliente = new TextBox();
            lblTelefonoCliente = new Label();
            txtCedulaCliente = new TextBox();
            cmbCliente = new ComboBox();
            lblCliente = new Label();
            lblCedulaCliente = new Label();
            gbProductos = new GroupBox();
            btnAgregar = new Button();
            nudCantidad = new NumericUpDown();
            lblCantidad = new Label();
            txtCategoria = new TextBox();
            lblCategoria = new Label();
            txtPrecioVenta = new TextBox();
            lblPrecioVenta = new Label();
            txtStockDisponible = new TextBox();
            cmbProducto = new ComboBox();
            lblProducto = new Label();
            lblStockDisponible = new Label();
            gbDetalleVenta = new GroupBox();
            dgvDetalleVenta = new DataGridView();
            gbResumenVenta = new GroupBox();
            txtTotal = new TextBox();
            lblTotal = new Label();
            txtIVA = new TextBox();
            lblIVA = new Label();
            txtSubtotal = new TextBox();
            lblSubtotal = new Label();
            btnVolver = new Button();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnAceptar = new Button();
            btnBuscar = new Button();
            pnlEncabezado.SuspendLayout();
            gbDatosVenta.SuspendLayout();
            gbCliente.SuspendLayout();
            gbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            gbDetalleVenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            gbResumenVenta.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.DarkGreen;
            pnlEncabezado.Controls.Add(lblUsuario);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.ForeColor = Color.Black;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1182, 65);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(1050, 26);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(50, 20);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "label1";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(455, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(331, 41);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "REGISTRO DE VENTAS";
            // 
            // gbDatosVenta
            // 
            gbDatosVenta.BackColor = Color.Transparent;
            gbDatosVenta.Controls.Add(dtpFechaVenta);
            gbDatosVenta.Controls.Add(lblNumeroVenta);
            gbDatosVenta.Controls.Add(txtNumeroVenta);
            gbDatosVenta.Controls.Add(lblFechaVenta);
            gbDatosVenta.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbDatosVenta.Location = new Point(20, 99);
            gbDatosVenta.Name = "gbDatosVenta";
            gbDatosVenta.Size = new Size(1100, 105);
            gbDatosVenta.TabIndex = 34;
            gbDatosVenta.TabStop = false;
            gbDatosVenta.Text = "Datos de la venta";
            // 
            // dtpFechaVenta
            // 
            dtpFechaVenta.Enabled = false;
            dtpFechaVenta.Location = new Point(792, 52);
            dtpFechaVenta.MaxDate = new DateTime(2026, 11, 27, 0, 0, 0, 0);
            dtpFechaVenta.MinDate = new DateTime(2026, 11, 27, 0, 0, 0, 0);
            dtpFechaVenta.Name = "dtpFechaVenta";
            dtpFechaVenta.Size = new Size(250, 30);
            dtpFechaVenta.TabIndex = 3;
            dtpFechaVenta.Value = new DateTime(2026, 11, 27, 0, 0, 0, 0);
            // 
            // lblNumeroVenta
            // 
            lblNumeroVenta.AutoSize = true;
            lblNumeroVenta.Location = new Point(71, 26);
            lblNumeroVenta.Name = "lblNumeroVenta";
            lblNumeroVenta.Size = new Size(154, 23);
            lblNumeroVenta.TabIndex = 0;
            lblNumeroVenta.Text = "Número de venta:";
            // 
            // txtNumeroVenta
            // 
            txtNumeroVenta.Location = new Point(71, 52);
            txtNumeroVenta.Name = "txtNumeroVenta";
            txtNumeroVenta.ReadOnly = true;
            txtNumeroVenta.Size = new Size(250, 30);
            txtNumeroVenta.TabIndex = 0;
            // 
            // lblFechaVenta
            // 
            lblFechaVenta.AutoSize = true;
            lblFechaVenta.Location = new Point(792, 26);
            lblFechaVenta.Name = "lblFechaVenta";
            lblFechaVenta.Size = new Size(60, 23);
            lblFechaVenta.TabIndex = 2;
            lblFechaVenta.Text = "\tFecha:";
            // 
            // gbCliente
            // 
            gbCliente.BackColor = Color.Transparent;
            gbCliente.Controls.Add(txtTelefonoCliente);
            gbCliente.Controls.Add(lblTelefonoCliente);
            gbCliente.Controls.Add(txtCedulaCliente);
            gbCliente.Controls.Add(cmbCliente);
            gbCliente.Controls.Add(lblCliente);
            gbCliente.Controls.Add(lblCedulaCliente);
            gbCliente.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbCliente.Location = new Point(20, 209);
            gbCliente.Name = "gbCliente";
            gbCliente.Size = new Size(1100, 105);
            gbCliente.TabIndex = 35;
            gbCliente.TabStop = false;
            gbCliente.Text = "Datos del cliente";
            // 
            // txtTelefonoCliente
            // 
            txtTelefonoCliente.Location = new Point(446, 53);
            txtTelefonoCliente.Name = "txtTelefonoCliente";
            txtTelefonoCliente.ReadOnly = true;
            txtTelefonoCliente.Size = new Size(250, 30);
            txtTelefonoCliente.TabIndex = 6;
            // 
            // lblTelefonoCliente
            // 
            lblTelefonoCliente.AutoSize = true;
            lblTelefonoCliente.Location = new Point(446, 26);
            lblTelefonoCliente.Name = "lblTelefonoCliente";
            lblTelefonoCliente.Size = new Size(83, 23);
            lblTelefonoCliente.TabIndex = 5;
            lblTelefonoCliente.Text = "Teléfono:";
            // 
            // txtCedulaCliente
            // 
            txtCedulaCliente.Location = new Point(792, 52);
            txtCedulaCliente.Name = "txtCedulaCliente";
            txtCedulaCliente.ReadOnly = true;
            txtCedulaCliente.Size = new Size(250, 30);
            txtCedulaCliente.TabIndex = 4;
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(71, 52);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(250, 31);
            cmbCliente.TabIndex = 4;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(71, 26);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(163, 23);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Seleccionar cliente:";
            // 
            // lblCedulaCliente
            // 
            lblCedulaCliente.AutoSize = true;
            lblCedulaCliente.Location = new Point(792, 26);
            lblCedulaCliente.Name = "lblCedulaCliente";
            lblCedulaCliente.Size = new Size(70, 23);
            lblCedulaCliente.TabIndex = 2;
            lblCedulaCliente.Text = "Cédula:";
            // 
            // gbProductos
            // 
            gbProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbProductos.BackColor = Color.Transparent;
            gbProductos.Controls.Add(btnAgregar);
            gbProductos.Controls.Add(nudCantidad);
            gbProductos.Controls.Add(lblCantidad);
            gbProductos.Controls.Add(txtCategoria);
            gbProductos.Controls.Add(lblCategoria);
            gbProductos.Controls.Add(txtPrecioVenta);
            gbProductos.Controls.Add(lblPrecioVenta);
            gbProductos.Controls.Add(txtStockDisponible);
            gbProductos.Controls.Add(cmbProducto);
            gbProductos.Controls.Add(lblProducto);
            gbProductos.Controls.Add(lblStockDisponible);
            gbProductos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbProductos.Location = new Point(20, 320);
            gbProductos.Name = "gbProductos";
            gbProductos.Size = new Size(1100, 189);
            gbProductos.TabIndex = 36;
            gbProductos.TabStop = false;
            gbProductos.Text = "Agregar productos";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(25, 135, 84);
            btnAgregar.FlatStyle = FlatStyle.Popup;
            btnAgregar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(863, 122);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(120, 42);
            btnAgregar.TabIndex = 45;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // nudCantidad
            // 
            nudCantidad.DecimalPlaces = 2;
            nudCantidad.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudCantidad.Location = new Point(446, 135);
            nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(250, 30);
            nudCantidad.TabIndex = 10;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(446, 108);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(88, 23);
            lblCantidad.TabIndex = 9;
            lblCantidad.Text = "Cantidad:";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(446, 57);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.ReadOnly = true;
            txtCategoria.Size = new Size(250, 30);
            txtCategoria.TabIndex = 8;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(446, 29);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(93, 23);
            lblCategoria.TabIndex = 7;
            lblCategoria.Text = "Categoría:";
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(71, 134);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.ReadOnly = true;
            txtPrecioVenta.Size = new Size(250, 30);
            txtPrecioVenta.TabIndex = 6;
            // 
            // lblPrecioVenta
            // 
            lblPrecioVenta.AutoSize = true;
            lblPrecioVenta.Location = new Point(71, 108);
            lblPrecioVenta.Name = "lblPrecioVenta";
            lblPrecioVenta.Size = new Size(138, 23);
            lblPrecioVenta.TabIndex = 5;
            lblPrecioVenta.Text = "Precio de venta:";
            // 
            // txtStockDisponible
            // 
            txtStockDisponible.Location = new Point(792, 57);
            txtStockDisponible.Name = "txtStockDisponible";
            txtStockDisponible.ReadOnly = true;
            txtStockDisponible.Size = new Size(250, 30);
            txtStockDisponible.TabIndex = 4;
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(71, 56);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(250, 31);
            cmbProducto.TabIndex = 4;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(71, 29);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(184, 23);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Seleccionar producto:";
            // 
            // lblStockDisponible
            // 
            lblStockDisponible.AutoSize = true;
            lblStockDisponible.Location = new Point(792, 29);
            lblStockDisponible.Name = "lblStockDisponible";
            lblStockDisponible.Size = new Size(149, 23);
            lblStockDisponible.TabIndex = 2;
            lblStockDisponible.Text = "Stock disponible:";
            // 
            // gbDetalleVenta
            // 
            gbDetalleVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbDetalleVenta.BackColor = Color.Transparent;
            gbDetalleVenta.Controls.Add(dgvDetalleVenta);
            gbDetalleVenta.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbDetalleVenta.Location = new Point(20, 515);
            gbDetalleVenta.Name = "gbDetalleVenta";
            gbDetalleVenta.Size = new Size(1100, 299);
            gbDetalleVenta.TabIndex = 37;
            gbDetalleVenta.TabStop = false;
            gbDetalleVenta.Text = "Detalle de productos";
            // 
            // dgvDetalleVenta
            // 
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AllowUserToDeleteRows = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVenta.BackgroundColor = Color.FromArgb(232, 245, 233);
            dgvDetalleVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVenta.Location = new Point(18, 39);
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.RowHeadersVisible = false;
            dgvDetalleVenta.RowHeadersWidth = 51;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.Size = new Size(1062, 238);
            dgvDetalleVenta.TabIndex = 0;
            // 
            // gbResumenVenta
            // 
            gbResumenVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbResumenVenta.BackColor = Color.Transparent;
            gbResumenVenta.Controls.Add(txtTotal);
            gbResumenVenta.Controls.Add(lblTotal);
            gbResumenVenta.Controls.Add(txtIVA);
            gbResumenVenta.Controls.Add(lblIVA);
            gbResumenVenta.Controls.Add(txtSubtotal);
            gbResumenVenta.Controls.Add(lblSubtotal);
            gbResumenVenta.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbResumenVenta.Location = new Point(20, 820);
            gbResumenVenta.Name = "gbResumenVenta";
            gbResumenVenta.Size = new Size(1100, 173);
            gbResumenVenta.TabIndex = 38;
            gbResumenVenta.TabStop = false;
            gbResumenVenta.Text = "Resumen de la venta";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(797, 123);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(250, 30);
            txtTotal.TabIndex = 17;
            txtTotal.Text = "₡0,00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(692, 123);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(54, 23);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "Total:";
            // 
            // txtIVA
            // 
            txtIVA.Location = new Point(797, 74);
            txtIVA.Name = "txtIVA";
            txtIVA.ReadOnly = true;
            txtIVA.Size = new Size(250, 30);
            txtIVA.TabIndex = 15;
            txtIVA.Text = "₡0,00";
            // 
            // lblIVA
            // 
            lblIVA.AutoSize = true;
            lblIVA.Location = new Point(692, 74);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(99, 23);
            lblIVA.TabIndex = 14;
            lblIVA.Text = "IVA (13 %):";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(797, 29);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.ReadOnly = true;
            txtSubtotal.Size = new Size(250, 30);
            txtSubtotal.TabIndex = 13;
            txtSubtotal.Text = "₡0,00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(692, 32);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(84, 23);
            lblSubtotal.TabIndex = 12;
            lblSubtotal.Text = "Subtotal:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(121, 85, 72);
            btnVolver.FlatStyle = FlatStyle.Popup;
            btnVolver.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(860, 999);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(120, 42);
            btnVolver.TabIndex = 43;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(734, 999);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 42);
            btnLimpiar.TabIndex = 42;
            btnLimpiar.Text = "Cancelar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(608, 999);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 42);
            btnEliminar.TabIndex = 41;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(13, 110, 253);
            btnModificar.FlatStyle = FlatStyle.Popup;
            btnModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(356, 999);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 42);
            btnModificar.TabIndex = 40;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(25, 135, 84);
            btnAceptar.FlatStyle = FlatStyle.Popup;
            btnAceptar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(230, 999);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(120, 42);
            btnAceptar.TabIndex = 39;
            btnAceptar.Text = "Registrar";
            btnAceptar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(121, 82, 160);
            btnBuscar.FlatStyle = FlatStyle.Popup;
            btnBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(482, 999);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 42);
            btnBuscar.TabIndex = 44;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // FrmVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 1053);
            Controls.Add(btnBuscar);
            Controls.Add(btnVolver);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAceptar);
            Controls.Add(gbResumenVenta);
            Controls.Add(gbDetalleVenta);
            Controls.Add(gbProductos);
            Controls.Add(gbCliente);
            Controls.Add(gbDatosVenta);
            Controls.Add(pnlEncabezado);
            DoubleBuffered = true;
            Name = "FrmVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmVentas";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            gbDatosVenta.ResumeLayout(false);
            gbDatosVenta.PerformLayout();
            gbCliente.ResumeLayout(false);
            gbCliente.PerformLayout();
            gbProductos.ResumeLayout(false);
            gbProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            gbDetalleVenta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            gbResumenVenta.ResumeLayout(false);
            gbResumenVenta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private GroupBox gbDatosVenta;
        private Label lblNumeroVenta;
        private TextBox txtNumeroVenta;
        private Label lblFechaVenta;
        private DateTimePicker dtpFechaVenta;
        private Label lblCliente;
        private Label lblCedulaCliente;
        private ComboBox cmbCliente;
        private TextBox txtTelefonoCliente;
        private Label lblTelefonoCliente;
        private TextBox txtCedulaCliente;
        private GroupBox gbCliente;
        private GroupBox gbProductos;
        private TextBox txtPrecioVenta;
        private Label lblPrecioVenta;
        private TextBox txtStockDisponible;
        private ComboBox cmbProducto;
        private Label lblProducto;
        private Label lblStockDisponible;
        private TextBox txtCategoria;
        private Label lblCategoria;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private GroupBox gbDetalleVenta;
        private DataGridView dgvDetalleVenta;
        private GroupBox gbResumenVenta;
        private TextBox txtSubtotal;
        private Label lblSubtotal;
        private Label lblIVA;
        private TextBox txtIVA;
        private TextBox txtTotal;
        private Label lblTotal;
        private Button btnVolver;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnAceptar;
        private Button btnBuscar;
        private Button btnAgregar;
        private Label lblUsuario;
    }
}