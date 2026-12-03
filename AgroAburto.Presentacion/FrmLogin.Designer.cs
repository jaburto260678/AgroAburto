namespace AgroAburto.Presentacion
{
    partial class FrmLogin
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
            fileSystemWatcher1 = new FileSystemWatcher();
            fileSystemWatcher2 = new FileSystemWatcher();
            pnlLogin = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            chkMostrarClave = new CheckBox();
            btnEntrar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher2).BeginInit();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // fileSystemWatcher2
            // 
            fileSystemWatcher2.EnableRaisingEvents = true;
            fileSystemWatcher2.SynchronizingObject = this;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(btnSalir);
            pnlLogin.Controls.Add(btnEntrar);
            pnlLogin.Controls.Add(chkMostrarClave);
            pnlLogin.Controls.Add(txtClave);
            pnlLogin.Controls.Add(lblClave);
            pnlLogin.Controls.Add(txtUsuario);
            pnlLogin.Controls.Add(lblUsuario);
            pnlLogin.Controls.Add(lblSubtitulo);
            pnlLogin.Controls.Add(lblTitulo);
            pnlLogin.Location = new Point(255, 55);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(390, 450);
            pnlLogin.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(20, 35);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(350, 55);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "AgroAburto";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.ForeColor = Color.Gray;
            lblSubtitulo.Location = new Point(20, 95);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(350, 30);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de gestión agrícola";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(40, 150);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(169, 23);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Nombre de usuario:";
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(40, 178);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(310, 31);
            txtUsuario.TabIndex = 3;
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClave.Location = new Point(40, 225);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(104, 23);
            lblClave.TabIndex = 4;
            lblClave.Text = "Contraseña:";
            // 
            // txtClave
            // 
            txtClave.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClave.Location = new Point(40, 253);
            txtClave.MaxLength = 100;
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(310, 31);
            txtClave.TabIndex = 5;
            txtClave.UseSystemPasswordChar = true;
            // 
            // chkMostrarClave
            // 
            chkMostrarClave.AutoSize = true;
            chkMostrarClave.Location = new Point(40, 295);
            chkMostrarClave.Name = "chkMostrarClave";
            chkMostrarClave.Size = new Size(158, 24);
            chkMostrarClave.TabIndex = 6;
            chkMostrarClave.Text = "Mostrar contraseña";
            chkMostrarClave.UseVisualStyleBackColor = true;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.DarkGreen;
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(40, 340);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(310, 45);
            btnEntrar.TabIndex = 7;
            btnEntrar.Text = "ENTRAR";
            btnEntrar.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.ControlDark;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(40, 395);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(310, 45);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 246, 242);
            ClientSize = new Size(882, 553);
            Controls.Add(pnlLogin);
            ForeColor = Color.DarkGreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AgroAburto - Inicio de sesión";
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher2).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FileSystemWatcher fileSystemWatcher1;
        private FileSystemWatcher fileSystemWatcher2;
        private Panel pnlLogin;
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblSubtitulo;
        private Label lblClave;
        private TextBox txtUsuario;
        private CheckBox chkMostrarClave;
        private TextBox txtClave;
        private Button btnSalir;
        private Button btnEntrar;
    }
}