
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgroAburto.Entidades;

namespace AgroAburto.Presentacion
{
    public partial class FrmMenu : Form
    {
        //Declaracion de variable usuario actual.
        private Usuario? usuarioActual;

        public FrmMenu()
        {
            InitializeComponent();

            btnCerrarSesion.Click += btnCerrarSesion_Click;
            pnlMenu.BackColor = Utilidades.VerdePrincipal;
            this.BackColor = Utilidades.FondoPrincipal;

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
        }

        //Constructor que recibe el usuario autenticado.
        public FrmMenu(Usuario usuario) : this()
        {
            usuarioActual = usuario;

            txtUsuarioLogueado.Text =
                $"{usuario.NombreUsuario}{Environment.NewLine}{usuario.Rol}";

            //Configurar permisos según el rol.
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

        //Accion boton productos.
        private void btnProductos_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (FrmProductos formulario = new FrmProductos(usuarioActual))
            {
                formulario.ShowDialog();
            }
            this.Show();
        }

        //Accion boton clientes.
        private void btnClientes_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (FrmClientes formulario = new FrmClientes(usuarioActual))
            {
                formulario.ShowDialog();
            }

            this.Show();
        }

        //Accion boton proveedores.
        private void btnProveedores_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (FrmProveedores formulario = new FrmProveedores(usuarioActual))
            {
                formulario.ShowDialog();
            }
            this.Show();
        }

        //Accion boton usuarios.
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (FrmUsuarios formulario = new FrmUsuarios(usuarioActual))
            {
                formulario.ShowDialog();
            }
            this.Show();
        }

        //Accion boton ventas.
        private void btnVentas_Click(object sender, EventArgs e)
        {
            //Oculta menu principal. 
            this.Hide();
            //Abre Ventas
            using (FrmVentas formulario = new FrmVentas(usuarioActual!))
            {
                formulario.ShowDialog();
            }
            //Muestra menu principal.
            this.Show();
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
