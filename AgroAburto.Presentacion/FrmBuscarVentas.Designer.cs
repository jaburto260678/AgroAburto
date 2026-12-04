namespace AgroAburto.Presentacion
{
    partial class FrmBuscarVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBuscarVentas));
            pnlEncabezado = new Panel();
            lblUsuario = new Label();
            lblTitulo = new Label();
            gbVentas = new GroupBox();
            dgvVentas = new DataGridView();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            chkEstado = new CheckBox();
            pnlEncabezado.SuspendLayout();
            gbVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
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
            pnlEncabezado.TabIndex = 23;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(1049, 26);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(50, 20);
            lblUsuario.TabIndex = 5;
            lblUsuario.Text = "label1";
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(455, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(265, 41);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "LISTA DE VENTAS";
            // 
            // gbVentas
            // 
            gbVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbVentas.BackColor = Color.FromArgb(232, 245, 233);
            gbVentas.Controls.Add(dgvVentas);
            gbVentas.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            gbVentas.Location = new Point(12, 152);
            gbVentas.Name = "gbVentas";
            gbVentas.Size = new Size(1158, 400);
            gbVentas.TabIndex = 38;
            gbVentas.TabStop = false;
            gbVentas.Text = "Lista de facturas";
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.Anchor = AnchorStyles.Top;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentas.Location = new Point(18, 39);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.RowHeadersWidth = 51;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(1123, 320);
            dgvVentas.TabIndex = 0;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(138, 101);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(372, 38);
            txtBuscar.TabIndex = 39;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(121, 82, 160);
            btnBuscar.FlatStyle = FlatStyle.Popup;
            btnBuscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(12, 92);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 47);
            btnBuscar.TabIndex = 40;
            btnBuscar.Text = "Buscar:";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // chkEstado
            // 
            chkEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkEstado.AutoSize = true;
            chkEstado.BackColor = Color.Transparent;
            chkEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkEstado.Location = new Point(1028, 101);
            chkEstado.Name = "chkEstado";
            chkEstado.Size = new Size(125, 32);
            chkEstado.TabIndex = 41;
            chkEstado.Text = "Inactivos ";
            chkEstado.UseVisualStyleBackColor = false;
            // 
            // FrmBuscarVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 653);
            Controls.Add(chkEstado);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(gbVentas);
            Controls.Add(pnlEncabezado);
            DoubleBuffered = true;
            Name = "FrmBuscarVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmBuscarVentas";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            gbVentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblUsuario;
        private GroupBox gbVentas;
        private DataGridView dgvVentas;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private CheckBox chkEstado;
    }
}