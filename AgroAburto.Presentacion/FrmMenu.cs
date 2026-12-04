using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AgroAburto.Entidades;

namespace AgroAburto.Presentacion
{
    public partial class FrmMenu : Form
    {
        //Declaracion de variable usuario actual.
        private Usuario? usuarioActual;

        //Formulario que se muestra actualmente en el panel.
        private Form? formularioActual;

        public FrmMenu()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            //Configurar eventos.
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            btnInicio.Click += btnInicio_Click;

            //Configurar colores.
            pnlMenu.BackColor = Utilidades.VerdePrincipal;
            pnlContenido.BackColor = Utilidades.FondoPrincipal;
            this.BackColor = Utilidades.FondoPrincipal;

            //Configurar botones del menu.
            Utilidades.ConfigurarBotonesMenu(
                flpOpciones,
                btnInicio,
                btnProductos,
                btnClientes,
                btnProveedores,
                btnUsuarios,
                btnVentas,
                btnReportes,
                btnCerrarSesion
            );

            //Configuracion del contenedor de opciones.
            flpOpciones.AutoSize = false;
            flpOpciones.AutoScroll = true;
            flpOpciones.WrapContents = false;
            flpOpciones.FlowDirection = FlowDirection.TopDown;

            //Ajustar el contenedor al espacio disponible.
            flpOpciones.Width = pnlMenu.ClientSize.Width;
            flpOpciones.Height = pnlMenu.ClientSize.Height - flpOpciones.Top;

            //Adaptar el contenedor al cambiar el tamaño de la ventana.
            pnlMenu.Resize += (s, e) =>
            {
                flpOpciones.Width = pnlMenu.ClientSize.Width;
                flpOpciones.Height = pnlMenu.ClientSize.Height - flpOpciones.Top;
            };

            //Mostrar pantalla inicial.
            MostrarInicio();
        }

        //Constructor que recibe el usuario autenticado.
        public FrmMenu(Usuario usuario) : this()
        {
            usuarioActual = usuario;

            txtUsuarioLogueado.Text =
                $"{usuario.NombreUsuario}{Environment.NewLine}{usuario.Rol}";

            // Configurar permisos según el rol.
            Utilidades.ConfigurarPermisosMenu(
                usuario.Rol,
                btnInicio,
                btnProductos,
                btnClientes,
                btnProveedores,
                btnUsuarios,
                btnVentas,
                btnReportes
            );
        }

        //Metodo para mostrar el contenido inicial.
        private void MostrarInicio()
        {
            pnlContenido.SuspendLayout();

            try
            {
                //Retirar y liberar los controles anteriores.
                while (pnlContenido.Controls.Count > 0)
                {
                    Control control = pnlContenido.Controls[0];

                    pnlContenido.Controls.Remove(control);
                    control.Dispose();
                }

                string rutaImagen = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Recursos",
                    "FondoInicioAgroAburto.jpg"
                );

                PictureBox fondo = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = Utilidades.FondoPrincipal,
                    SizeMode = PictureBoxSizeMode.StretchImage
                };

                if (File.Exists(rutaImagen))
                {
                    using (Image imagenOriginal = Image.FromFile(rutaImagen))
                    {
                        fondo.Image = new Bitmap(imagenOriginal);
                    }
                }

                Label lblBienvenida = new Label
                {
                    Text = "Bienvenido a AgroAburto",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 22, FontStyle.Bold),
                    ForeColor = Utilidades.VerdePrincipal,
                    BackColor = Color.Transparent
                };

                fondo.Controls.Add(lblBienvenida);
                lblBienvenida.BringToFront();

                pnlContenido.Controls.Add(fondo);
            }
            finally
            {
                pnlContenido.ResumeLayout(true);
            }
        }

        //Metodo para abrir formularios dentro del panel principal.
        private void MostrarFormularioEnPanel(Form formulario)
        {
            pnlContenido.SuspendLayout();

            try
            {
                //Cerrar el formulario anterior si existe.
                if (formularioActual != null)
                {
                    Form anterior = formularioActual;
                    formularioActual = null;

                    pnlContenido.Controls.Remove(anterior);
                    anterior.Close();
                }

                //Retirar y liberar los controles anteriores.
                while (pnlContenido.Controls.Count > 0)
                {
                    Control control = pnlContenido.Controls[0];

                    pnlContenido.Controls.Remove(control);
                    control.Dispose();
                }

                //Configurar el formulario como contenido del panel.
                formulario.TopLevel = false;
                formulario.FormBorderStyle = FormBorderStyle.None;
                formulario.Dock = DockStyle.Fill;

                //Guardar referencia del formulario actual.
                formularioActual = formulario;

                //Detectar cuando se cierre el formulario.
                formulario.FormClosed += FormularioActual_FormClosed;

                //Agregar y mostrar el formulario.
                pnlContenido.Controls.Add(formulario);
                formulario.Show();
                formulario.BringToFront();
            }
            finally
            {
                pnlContenido.ResumeLayout(true);
            }
        }

        //Evento cuando se cierra un formulario del panel.
        private void FormularioActual_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (sender is Form formulario)
            {
                pnlContenido.Controls.Remove(formulario);

                //Regresar al inicio cuando se cierre el formulario actual.
                if (ReferenceEquals(formularioActual, formulario))
                {
                    formularioActual = null;
                    MostrarInicio();
                }
            }
        }

        //Accion boton inicio.
        private void btnInicio_Click(object? sender, EventArgs e)
        {
            if (formularioActual != null)
            {
                Form anterior = formularioActual;
                formularioActual = null;
                pnlContenido.Controls.Remove(anterior);
                anterior.Close();
            }

            MostrarInicio();
        }

        //Accion boton productos.
        private void btnProductos_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnPanel(new FrmProductos(usuarioActual!));
        }

        //Accion botón clientes.
        private void btnClientes_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnPanel(new FrmClientes(usuarioActual!));
        }

        //Accion boton proveedores.
        private void btnProveedores_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnPanel(new FrmProveedores(usuarioActual!));
        }

        //Accion boton usuarios.
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnPanel(new FrmUsuarios(usuarioActual!));
        }

        //Accion boton ventas.
        private void btnVentas_Click(object sender, EventArgs e)
        {
            MostrarFormularioEnPanel(new FrmVentas(usuarioActual!));
        }

        //Accion cerrar sesion.
        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
