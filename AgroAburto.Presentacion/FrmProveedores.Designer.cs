namespace AgroAburto.Presentacion
{
    partial class FrmProveedores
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProveedores));
            chkEstado = new CheckBox();
            btnBuscar = new Button();
            dgvProveedores = new DataGridView();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            lblTelefono = new Label();
            btnVolver = new Button();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            lblTipo = new Label();
            txtBuscar = new TextBox();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            lblCorreo = new Label();
            btnGuardar = new Button();
            cmbTipoProducto = new ComboBox();
            lblCedula = new Label();
            txtCedulaJuridica = new TextBox();
            lblDireccion = new Label();
            btnModificar = new Button();
            gbProveedor = new GroupBox();
            txtDireccion = new TextBox();
            lblTitulo = new Label();
            pnlEncabezado = new Panel();
            lblUsuario = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).BeginInit();
            gbProveedor.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            SuspendLayout();
            // 
            // chkEstado
            // 
            chkEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkEstado.AutoSize = true;
            chkEstado.BackColor = Color.Transparent;
            chkEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkEstado.Location = new Point(937, 558);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(125, 32);
            chkEstado.TabIndex = 31;
            chkEstado.Text = "Inactivos ";
            chkEstado.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(121, 82, 160);
            btnBuscar.FlatStyle = FlatStyle.Popup;
            btnBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(300, 552);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 42);
            btnBuscar.TabIndex = 29;
            btnBuscar.Text = "Buscar:";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // dgvProveedores
            // 
            dgvProveedores.AllowUserToAddRows = false;
            dgvProveedores.AllowUserToDeleteRows = false;
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.BackgroundColor = Color.FromArgb(232, 245, 233);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProveedores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProveedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProveedores.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProveedores.Location = new Point(46, 618);
            dgvProveedores.MultiSelect = false;
            dgvProveedores.Name = "dgvProveedores";
            dgvProveedores.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvProveedores.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvProveedores.RowHeadersVisible = false;
            dgvProveedores.RowHeadersWidth = 51;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.Size = new Size(1100, 450);
            dgvProveedores.TabIndex = 28;
            dgvProveedores.CellClick += dgvProveedores_CellClick;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(42, 44);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(81, 23);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(42, 70);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 30);
            txtNombre.TabIndex = 0;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(417, 44);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(90, 23);
            lblApellidos.TabIndex = 1;
            lblApellidos.Text = "Apellidos:";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(417, 71);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(250, 30);
            txtApellidos.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(807, 44);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(83, 23);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(121, 85, 72);
            btnVolver.FlatStyle = FlatStyle.Popup;
            btnVolver.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.White;
            btnVolver.Location = new Point(733, 492);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(120, 42);
            btnVolver.TabIndex = 27;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(807, 70);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(250, 30);
            txtTelefono.TabIndex = 2;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(42, 148);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(250, 30);
            txtCorreo.TabIndex = 3;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(417, 122);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(51, 23);
            lblTipo.TabIndex = 4;
            lblTipo.Text = "Tipo:";
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(440, 552);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(372, 38);
            txtBuscar.TabIndex = 30;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(108, 117, 125);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(607, 492);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 42);
            btnLimpiar.TabIndex = 26;
            btnLimpiar.Text = "Cancelar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(220, 53, 69);
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(481, 492);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 42);
            btnEliminar.TabIndex = 25;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(42, 122);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(162, 23);
            lblCorreo.TabIndex = 3;
            lblCorreo.Text = "Correo electrónico:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatStyle = FlatStyle.Popup;
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(229, 492);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 42);
            btnGuardar.TabIndex = 23;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cmbTipoProducto
            // 
            cmbTipoProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoProducto.FormattingEnabled = true;
            cmbTipoProducto.Location = new Point(417, 147);
            cmbTipoProducto.Name = "cmbTipoProducto";
            cmbTipoProducto.Size = new Size(250, 31);
            cmbTipoProducto.TabIndex = 4;
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(807, 122);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(70, 23);
            lblCedula.TabIndex = 5;
            lblCedula.Text = "Cédula:";
            // 
            // txtCedulaJuridica
            // 
            txtCedulaJuridica.Location = new Point(807, 148);
            txtCedulaJuridica.Name = "txtCedulaJuridica";
            txtCedulaJuridica.Size = new Size(250, 30);
            txtCedulaJuridica.TabIndex = 5;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(42, 201);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(90, 23);
            lblDireccion.TabIndex = 6;
            lblDireccion.Text = "Dirección:";
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(13, 110, 253);
            btnModificar.FlatStyle = FlatStyle.Popup;
            btnModificar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(355, 492);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(120, 42);
            btnModificar.TabIndex = 24;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // gbProveedor
            // 
            gbProveedor.Anchor = AnchorStyles.Top;
            gbProveedor.BackColor = Color.Transparent;
            gbProveedor.Controls.Add(lblNombre);
            gbProveedor.Controls.Add(txtNombre);
            gbProveedor.Controls.Add(lblApellidos);
            gbProveedor.Controls.Add(txtApellidos);
            gbProveedor.Controls.Add(lblTelefono);
            gbProveedor.Controls.Add(txtTelefono);
            gbProveedor.Controls.Add(lblCorreo);
            gbProveedor.Controls.Add(txtCorreo);
            gbProveedor.Controls.Add(lblTipo);
            gbProveedor.Controls.Add(cmbTipoProducto);
            gbProveedor.Controls.Add(lblCedula);
            gbProveedor.Controls.Add(txtCedulaJuridica);
            gbProveedor.Controls.Add(lblDireccion);
            gbProveedor.Controls.Add(txtDireccion);
            gbProveedor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbProveedor.Location = new Point(57, 113);
            gbProveedor.Name = "gbProveedor";
            gbProveedor.Size = new Size(1100, 350);
            gbProveedor.TabIndex = 22;
            gbProveedor.TabStop = false;
            gbProveedor.Text = "Datos del cliente";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(42, 227);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(625, 88);
            txtDireccion.TabIndex = 6;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(455, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(412, 41);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE PROVEEDORES";
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.DarkGreen;
            pnlEncabezado.Controls.Add(lblUsuario);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1182, 65);
            pnlEncabezado.TabIndex = 21;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(1050, 26);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(50, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "label1";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FrmProveedores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 1153);
            Controls.Add(chkEstado);
            Controls.Add(btnBuscar);
            Controls.Add(dgvProveedores);
            Controls.Add(btnVolver);
            Controls.Add(txtBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnModificar);
            Controls.Add(gbProveedor);
            Controls.Add(pnlEncabezado);
            DoubleBuffered = true;
            Name = "FrmProveedores";
            Text = "FrmProveedores";
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).EndInit();
            gbProveedor.ResumeLayout(false);
            gbProveedor.PerformLayout();
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEstado;
        private Button btnBuscar;
        private DataGridView dgvProveedores;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private Label lblTelefono;
        private Button btnVolver;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Label lblTipo;
        private TextBox txtBuscar;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Label lblCorreo;
        private Button btnGuardar;
        private ComboBox cmbTipoProducto;
        private Label lblCedula;
        private TextBox txtCedulaJuridica;
        private Label lblDireccion;
        private Button btnModificar;
        private GroupBox gbProveedor;
        private TextBox txtDireccion;
        private Label lblTitulo;
        private Panel pnlEncabezado;
        private Label lblUsuario;
    }
}