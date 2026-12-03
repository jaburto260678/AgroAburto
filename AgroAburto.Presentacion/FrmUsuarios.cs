
using System;
using System.Linq;
using System.Windows.Forms;
using AgroAburto.Negocio.Servicios;
using AgroAburto.Entidades;

namespace AgroAburto.Presentacion
{
    public partial class FrmUsuarios : Form
    {
        //Instancia del servicio de usuarios.
        private readonly UsuarioServicio usuarioServicio = new UsuarioServicio();

        //Variable para guardar el ID del usuario seleccionado.
        private int idUsuarioSeleccionado = 0;

        private Usuario? usuarioActual;
        private string rolUsuario = "SinRol";

        //Constructor.
        public FrmUsuarios() : this(null)
        {
        }

        public FrmUsuarios(Usuario? usuario)
        {
            InitializeComponent();

            usuarioActual = usuario;

            if (usuarioActual != null)
            {
                rolUsuario = usuarioActual.Rol;

                Utilidades.MostrarUsuario(
                    lblUsuario,
                    usuarioActual.NombreUsuario,
                    usuarioActual.Rol);
            }
            else
            {
                lblUsuario.Visible = false;
            }

            //Conectar seleccion de usuarios.
            dgvProveedores.CellClick += dgvUsuarios_CellClick;

            //Configuracion de busqueda.
            Utilidades.ConfigurarBusqueda(
                btnBuscar,
                txtBuscar,
                this,
                checkBox: chkEstado,
                buscar: (texto, mostrarInactivos) =>
                    BuscarUsuarios(texto, mostrarInactivos)
            );

            //Configuracion del DataGridView.
            Utilidades.ConfigurarDataGridView(dgvProveedores, this);

            //Aplicar configuracion al cambiar el tamaño.
            this.Resize += (s, e) =>
            {
                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
            };

            //Centrar titulo.
            pnlEncabezado.Resize += (s, e) =>
                Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            //Centrar GroupBox.
            this.Resize += (s, e) =>
            {
                Utilidades.CentrarGroupBox(gbProveedor, this);
            };

            //Configuracion de botones.
            this.Resize += (s, e) =>
            {
                Utilidades.ConfigurarBotones(this,
                    btnGuardar,
                    btnModificar,
                    btnEliminar,
                    btnLimpiar,
                    btnVolver);
            };

            Utilidades.CentrarGroupBox(gbProveedor, this);

            Utilidades.ConfigurarBotones(this,
                btnGuardar,
                btnModificar,
                btnEliminar,
                btnLimpiar,
                btnVolver);

            //Opciones de roles.
            cmbRol.Items.AddRange(new object[]
            {
                "Administrador",
                "Vendedor",
                "Bodeguero"
            });

            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.SelectedIndex = -1;

            //Posicion del filtro.
            Utilidades.AlinearControlDerechaEnLinea(chkEstado, txtBuscar, 240);

            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            bool esAdministrador = rolUsuario == "Administrador";

            btnGuardar.Enabled = esAdministrador;
            btnModificar.Enabled = esAdministrador;
            btnEliminar.Enabled = esAdministrador;
            btnLimpiar.Enabled = esAdministrador;
            btnVolver.Enabled = true;
        }

        //Cargar usuarios en la lista.
        private void CargarUsuarios()
        {
            try
            {
                dgvProveedores.DataSource = null;

                var usuarios = usuarioServicio.ListarUsuarios();

                var lista = usuarios.Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Apellidos,
                    u.Telefono,
                    u.Correo,
                    u.Direccion,
                    u.Rol,
                    u.NombreUsuario,
                    u.FechaIngreso,
                    u.Activo
                }).ToList();

                dgvProveedores.AutoGenerateColumns = true;
                dgvProveedores.DataSource = lista;

                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los usuarios: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Buscar usuarios.
        private void BuscarUsuarios(string texto, bool mostrarInactivos = false)
        {
            try
            {
                var usuarios = usuarioServicio.ListarUsuarios();

                var filtrados = usuarios
                    .Where(u => !mostrarInactivos || !u.Activo)
                    .Where(u =>
                        string.IsNullOrWhiteSpace(texto) ||
                        u.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        u.Apellidos.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        u.Telefono.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        u.NombreUsuario.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        u.Rol.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (u.Correo ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase)
                    )
                    .ToList();

                var lista = filtrados.Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Apellidos,
                    u.Telefono,
                    u.Correo,
                    u.Direccion,
                    u.Rol,
                    u.NombreUsuario,
                    u.FechaIngreso,
                    u.Activo
                }).ToList();

                dgvProveedores.DataSource = null;
                dgvProveedores.DataSource = lista;

                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar usuarios: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Validar campos.
        private bool ValidarCampos()
        {
            if (!Utilidades.ValidarCampoTexto(txtNombre,
                "Ingrese el nombre del usuario"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtApellidos,
                "Ingrese los apellidos del usuario"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtTelefono,
                "Ingrese el teléfono del usuario"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtNombreUsuario,
                "Ingrese el nombre de usuario"))
                return false;

            if (!Utilidades.ValidarComboBox(cmbRol,
                "Seleccione el rol del usuario"))
                return false;

            //La contraseña es obligatoria al registrar.
            if (idUsuarioSeleccionado == 0)
            {
                if (!Utilidades.ValidarCampoTexto(txtClave,
                    "Ingrese la contraseña"))
                    return false;
            }

            return true;
        }

        //Crear objeto Usuario.
        private Usuario CrearUsuario()
        {
            return new Usuario(
                0,
                txtNombre.Text.Trim(),
                txtApellidos.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtCorreo.Text.Trim(),
                txtDireccion.Text.Trim(),
                DateTime.Now,
                true,
                cmbRol.Text.Trim(),
                txtNombreUsuario.Text.Trim(),
                txtClave.Text.Trim()
            );
        }

        //Guardar usuario.
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            try
            {
                if (!ValidarCampos())
                    return;

                Usuario usuario = CrearUsuario();

                usuarioServicio.RegistrarUsuario(usuario);

                CargarUsuarios();

                MessageBox.Show(
                    "Usuario registrado correctamente.",
                    "AgroAburto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el usuario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Seleccionar usuario de la lista.
        private void dgvUsuarios_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(
                dgvProveedores.Rows[e.RowIndex].Cells["Id"].Value
            );

            Usuario? usuario = usuarioServicio.ListarUsuarios()
                .FirstOrDefault(u => u.Id == id);

            if (usuario == null)
                return;

            idUsuarioSeleccionado = usuario.Id;

            txtNombre.Text = usuario.Nombre;
            txtApellidos.Text = usuario.Apellidos;
            txtTelefono.Text = usuario.Telefono;
            txtCorreo.Text = usuario.Correo;
            txtDireccion.Text = usuario.Direccion;

            cmbRol.SelectedItem = usuario.Rol;

            txtNombreUsuario.Text = usuario.NombreUsuario;

            //No mostrar la contraseña almacenada.
            txtClave.Clear();
        }

        //Modificar usuario.
        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            if (idUsuarioSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un usuario de la lista para modificar.");
                return;
            }

            if (!ValidarCampos())
                return;

            try
            {
                Usuario usuario = CrearUsuario();

                usuario.Id = idUsuarioSeleccionado;

                usuarioServicio.ActualizarUsuario(usuario);

                CargarUsuarios();

                MessageBox.Show("Usuario modificado correctamente.");

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al modificar el usuario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Desactivar usuario.
        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            if (idUsuarioSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un usuario de la lista para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea desactivar este usuario?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.No)
                return;

            try
            {
                usuarioServicio.DesactivarUsuario(idUsuarioSeleccionado);

                CargarUsuarios();

                MessageBox.Show("Usuario desactivado correctamente.");

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al desactivar el usuario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Limpiar formulario.
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            Utilidades.LimpiarControles(gbProveedor);

            idUsuarioSeleccionado = 0;

            dgvProveedores.ClearSelection();

            cmbRol.SelectedIndex = -1;

            txtClave.Clear();
        }

        //Volver al menú principal.
        private void btnVolver_Click(object? sender, EventArgs e)
        {
            Utilidades.VolverAlMenu(this);
        }
    }
}
