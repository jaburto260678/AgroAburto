
using System;
using System.Windows.Forms;
using AgroAburto.Entidades;
using AgroAburto.Negocio.Servicios;


namespace AgroAburto.Presentacion
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioServicio usuarioServicio =
            new UsuarioServicio();

        public FrmLogin()
        {
            InitializeComponent();

            //Conectar eventos.
            chkMostrarClave.CheckedChanged += chkMostrarClave_CheckedChanged;
            btnEntrar.Click += btnIngresar_Click;
            btnSalir.Click += btnSalir_Click;

            AcceptButton = btnEntrar;
        }

        //Mostrar u ocultar contraseña.
        private void chkMostrarClave_CheckedChanged(object? sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        //Iniciar sesion.
        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show(
                    "Ingrese su nombre de usuario.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show(
                    "Ingrese su contraseña.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtClave.Focus();
                return;
            }

            try
            {
                Usuario? usuario = usuarioServicio.AutenticarUsuario(
                    txtUsuario.Text.Trim(),
                    txtClave.Text
                );

                if (usuario == null)
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos, o el usuario está inactivo.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                //Abrir el menu con el usuario autenticado.
                Hide();

                using (FrmMenu menu = new FrmMenu(usuario))
                {
                    menu.ShowDialog();
                }

                //Limpiar los campos al regresar del menú.
                txtUsuario.Clear();
                txtClave.Clear();

                //Ocultar la contraseña nuevamente.
                chkMostrarClave.Checked = false;
                txtClave.UseSystemPasswordChar = true;

                //Mostrar nuevamente el login.
                Show();
                txtUsuario.Focus();

            }
            catch (Exception ex)
            {
                //Mensaje de error de incio de seccion.
                MessageBox.Show(
                    "Ocurrió un error al iniciar sesión:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Salir del sistema.
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
