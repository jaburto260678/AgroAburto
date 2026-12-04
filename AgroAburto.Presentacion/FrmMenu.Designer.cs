namespace AgroAburto.Presentacion
{
    partial class FrmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            pnlMenu = new Panel();
            txtUsuarioLogueado = new TextBox();
            lblUsuarioLogueado = new Label();
            flpOpciones = new FlowLayoutPanel();
            btnInicio = new Button();
            btnProductos = new Button();
            btnClientes = new Button();
            btnProveedores = new Button();
            btnUsuarios = new Button();
            btnVentas = new Button();
            btnReportes = new Button();
            btnCerrarSesion = new Button();
            lblSubtitulo = new Label();
            lblNombreSistema = new Label();
            pnlContenido = new Panel();
            lblTituloInicio = new Label();
            picFondoInicio = new PictureBox();
            pnlMenu.SuspendLayout();
            flpOpciones.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFondoInicio).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(23, 77, 53);
            pnlMenu.Controls.Add(txtUsuarioLogueado);
            pnlMenu.Controls.Add(lblUsuarioLogueado);
            pnlMenu.Controls.Add(flpOpciones);
            pnlMenu.Controls.Add(lblSubtitulo);
            pnlMenu.Controls.Add(lblNombreSistema);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(230, 1053);
            pnlMenu.TabIndex = 0;
            // 
            // txtUsuarioLogueado
            // 
            txtUsuarioLogueado.BackColor = Color.FromArgb(23, 77, 53);
            txtUsuarioLogueado.BorderStyle = BorderStyle.None;
            txtUsuarioLogueado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsuarioLogueado.ForeColor = Color.White;
            txtUsuarioLogueado.Location = new Point(13, 117);
            txtUsuarioLogueado.Multiline = true;
            txtUsuarioLogueado.Name = "txtUsuarioLogueado";
            txtUsuarioLogueado.ReadOnly = true;
            txtUsuarioLogueado.Size = new Size(190, 50);
            txtUsuarioLogueado.TabIndex = 4;
            txtUsuarioLogueado.TextAlign = HorizontalAlignment.Center;
            // 
            // lblUsuarioLogueado
            // 
            lblUsuarioLogueado.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuarioLogueado.ForeColor = Color.White;
            lblUsuarioLogueado.Location = new Point(10, 85);
            lblUsuarioLogueado.Name = "lblUsuarioLogueado";
            lblUsuarioLogueado.Size = new Size(210, 20);
            lblUsuarioLogueado.TabIndex = 3;
            lblUsuarioLogueado.Text = "Usuario:";
            lblUsuarioLogueado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpOpciones
            // 
            flpOpciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpOpciones.BackColor = Color.Transparent;
            flpOpciones.Controls.Add(btnInicio);
            flpOpciones.Controls.Add(btnProductos);
            flpOpciones.Controls.Add(btnClientes);
            flpOpciones.Controls.Add(btnProveedores);
            flpOpciones.Controls.Add(btnUsuarios);
            flpOpciones.Controls.Add(btnVentas);
            flpOpciones.Controls.Add(btnReportes);
            flpOpciones.Controls.Add(btnCerrarSesion);
            flpOpciones.FlowDirection = FlowDirection.TopDown;
            flpOpciones.Location = new Point(0, 175);
            flpOpciones.Margin = new Padding(5);
            flpOpciones.Name = "flpOpciones";
            flpOpciones.Padding = new Padding(10);
            flpOpciones.Size = new Size(230, 930);
            flpOpciones.TabIndex = 2;
            flpOpciones.WrapContents = false;
            // 
            // btnInicio
            // 
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInicio.ForeColor = Color.Black;
            btnInicio.Location = new Point(13, 15);
            btnInicio.Margin = new Padding(3, 5, 3, 5);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(190, 45);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            // 
            // btnProductos
            // 
            btnProductos.Cursor = Cursors.Hand;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProductos.ForeColor = Color.Black;
            btnProductos.Location = new Point(13, 70);
            btnProductos.Margin = new Padding(3, 5, 3, 5);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(190, 45);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnClientes
            // 
            btnClientes.Cursor = Cursors.Hand;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClientes.ForeColor = Color.Black;
            btnClientes.Location = new Point(13, 125);
            btnClientes.Margin = new Padding(3, 5, 3, 5);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(190, 45);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.Cursor = Cursors.Hand;
            btnProveedores.FlatStyle = FlatStyle.Flat;
            btnProveedores.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProveedores.ForeColor = Color.Black;
            btnProveedores.Location = new Point(13, 180);
            btnProveedores.Margin = new Padding(3, 5, 3, 5);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(190, 45);
            btnProveedores.TabIndex = 3;
            btnProveedores.Text = "Proveedores";
            btnProveedores.UseVisualStyleBackColor = true;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Cursor = Cursors.Hand;
            btnUsuarios.FlatStyle = FlatStyle.Flat;
            btnUsuarios.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUsuarios.ForeColor = Color.Black;
            btnUsuarios.Location = new Point(13, 235);
            btnUsuarios.Margin = new Padding(3, 5, 3, 5);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(190, 45);
            btnUsuarios.TabIndex = 4;
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            btnUsuarios.Click += btnUsuarios_Click;
            // 
            // btnVentas
            // 
            btnVentas.Cursor = Cursors.Hand;
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVentas.ForeColor = Color.Black;
            btnVentas.Location = new Point(13, 290);
            btnVentas.Margin = new Padding(3, 5, 3, 5);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(190, 45);
            btnVentas.TabIndex = 5;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnReportes
            // 
            btnReportes.Cursor = Cursors.Hand;
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportes.ForeColor = Color.Black;
            btnReportes.Location = new Point(13, 345);
            btnReportes.Margin = new Padding(3, 5, 3, 5);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(190, 45);
            btnReportes.TabIndex = 6;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = true;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrarSesion.Location = new Point(13, 398);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(190, 40);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(55, 50);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(117, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Gestión agrícola";
            // 
            // lblNombreSistema
            // 
            lblNombreSistema.AutoSize = true;
            lblNombreSistema.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreSistema.ForeColor = Color.White;
            lblNombreSistema.Location = new Point(3, 0);
            lblNombreSistema.Name = "lblNombreSistema";
            lblNombreSistema.Size = new Size(224, 41);
            lblNombreSistema.TabIndex = 0;
            lblNombreSistema.Text = "AGROABURTO";
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(lblTituloInicio);
            pnlContenido.Controls.Add(picFondoInicio);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.ForeColor = Color.White;
            pnlContenido.Location = new Point(230, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(952, 1053);
            pnlContenido.TabIndex = 1;
            // 
            // lblTituloInicio
            // 
            lblTituloInicio.AutoSize = true;
            lblTituloInicio.BackColor = Color.Transparent;
            lblTituloInicio.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloInicio.ForeColor = Color.DarkGreen;
            lblTituloInicio.Location = new Point(152, 300);
            lblTituloInicio.Name = "lblTituloInicio";
            lblTituloInicio.Size = new Size(531, 54);
            lblTituloInicio.TabIndex = 1;
            lblTituloInicio.Text = "¡Bienvenido a AgroAburto!";
            lblTituloInicio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picFondoInicio
            // 
            picFondoInicio.BackgroundImage = (Image)resources.GetObject("picFondoInicio.BackgroundImage");
            picFondoInicio.BackgroundImageLayout = ImageLayout.Stretch;
            picFondoInicio.Dock = DockStyle.Fill;
            picFondoInicio.Location = new Point(0, 0);
            picFondoInicio.Name = "picFondoInicio";
            picFondoInicio.Size = new Size(952, 1053);
            picFondoInicio.SizeMode = PictureBoxSizeMode.StretchImage;
            picFondoInicio.TabIndex = 0;
            picFondoInicio.TabStop = false;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1182, 1053);
            Controls.Add(pnlContenido);
            Controls.Add(pnlMenu);
            DoubleBuffered = true;
            IsMdiContainer = true;
            Location = new Point(20, 25);
            MinimumSize = new Size(1000, 650);
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AgroAburto - Menú Principal";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            flpOpciones.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFondoInicio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblNombreSistema;
        private FlowLayoutPanel flpOpciones;
        private Label lblSubtitulo;
        private Button btnInicio;
        private Button btnProductos;
        private Button btnClientes;
        private Button btnProveedores;
        private Button btnUsuarios;
        private Button btnVentas;
        private Button btnReportes;
        private Panel pnlContenido;
        private Label lblUsuarioLogueado;
        private Button btnCerrarSesion;
        private TextBox txtUsuarioLogueado;
        private Label lblTituloInicio;
        private PictureBox picFondoInicio;
    }
}