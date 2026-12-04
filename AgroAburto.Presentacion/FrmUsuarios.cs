
using System;
using System.Drawing;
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

            //Configuracion de busqueda.
            Utilidades.ConfigurarBusqueda(
                btnBuscar,
                txtBuscar,
                this,
                checkBox: chkEstado,
                buscar: (texto, mostrarInactivos) =>
                    BuscarUsuarios(texto, mostrarInactivos)
            );

            //Opciones de roles.
            cmbRol.Items.AddRange(new object[]
            {
                "Administrador",
                "Vendedor",
                "Bodeguero"
            });

            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.SelectedIndex = -1;

            //Ocultar controles heredados del formulario de proveedores
            //que no forman parte del registro de usuarios.
            lblCedula.Visible = false;
            txtCedulaJuridica.Visible = false;
            gbProveedor.Text = "Datos del usuario";

            //Configurar los colores y el DataGridView.
            ConfigurarColores();
            Utilidades.ConfigurarDataGridView(dgvProveedores, this);
            ConfigurarEstiloTabla();

            //Configurar botones.
            Utilidades.ConfigurarBotones(
                this,
                btnGuardar,
                btnModificar,
                btnEliminar,
                btnLimpiar,
                btnVolver);

            //Adaptar el formulario al espacio disponible en pnlContenido.
            AutoScroll = false;
            Resize += (s, e) => ConfigurarDisenoResponsivo();
            pnlEncabezado.Resize += (s, e) =>
                Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            ConfigurarPermisos();
            ConfigurarDisenoResponsivo();
        }

        //Configurar los colores del formulario.
        private void ConfigurarColores()
        {
            Color colorTexto = Utilidades.TextoPrincipal;

            //Etiquetas y títulos de los campos.
            lblNombre.ForeColor = colorTexto;
            lblApellidos.ForeColor = colorTexto;
            lblTelefono.ForeColor = colorTexto;
            lblCorreo.ForeColor = colorTexto;
            lblRol.ForeColor = colorTexto;
            lblDireccion.ForeColor = colorTexto;
            lblNombreUsuario.ForeColor = colorTexto;
            lblClave.ForeColor = colorTexto;
            gbProveedor.ForeColor = colorTexto;
            chkEstado.ForeColor = colorTexto;

            //Conservar el texto blanco del encabezado verde.
            lblTitulo.ForeColor = Color.White;
            lblUsuario.ForeColor = Color.White;

            //Texto de los campos.
            txtNombre.ForeColor = colorTexto;
            txtApellidos.ForeColor = colorTexto;
            txtTelefono.ForeColor = colorTexto;
            txtCorreo.ForeColor = colorTexto;
            txtDireccion.ForeColor = colorTexto;
            txtNombreUsuario.ForeColor = colorTexto;
            txtClave.ForeColor = colorTexto;
            cmbRol.ForeColor = colorTexto;
            txtBuscar.ForeColor = colorTexto;
        }

        //Adaptar los controles al tamaño del panel principal.
        private void ConfigurarDisenoResponsivo()
        {
            if (pnlEncabezado == null || gbProveedor == null || dgvProveedores == null)
                return;

            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;
            int margen = 18;

            //Encabezado.
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 58;
            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            if (lblUsuario.Visible)
            {
                lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                lblUsuario.Left = pnlEncabezado.ClientSize.Width - lblUsuario.Width - 14;
                lblUsuario.Top = (pnlEncabezado.Height - lblUsuario.Height) / 2;
            }

            //Panel de datos del usuario.
            gbProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbProveedor.Left = margen;
            gbProveedor.Top = pnlEncabezado.Bottom + 12;
            gbProveedor.Width = Math.Max(300, ancho - (margen * 2));

            int interior = 18;
            int separacion = 14;
            bool tresColumnas = gbProveedor.ClientSize.Width >= 850;
            int columnas = tresColumnas ? 3 : 2;
            int anchoColumna = (gbProveedor.ClientSize.Width - (interior * 2) -
                                (separacion * (columnas - 1))) / columnas;

            if (tresColumnas)
            {
                //Primera fila: nombre, apellidos y telefono.
                AjustarCampo(lblNombre, txtNombre, interior, 30, anchoColumna);
                AjustarCampo(lblApellidos, txtApellidos,
                    interior + anchoColumna + separacion, 30, anchoColumna);
                AjustarCampo(lblTelefono, txtTelefono,
                    interior + (anchoColumna + separacion) * 2, 30, anchoColumna);

                //Segunda fila: correo, rol y nombre de usuario.
                AjustarCampo(lblCorreo, txtCorreo, interior, 98, anchoColumna);
                AjustarCampo(lblRol, cmbRol,
                    interior + anchoColumna + separacion, 98, anchoColumna);
                AjustarCampo(lblNombreUsuario, txtNombreUsuario,
                    interior + (anchoColumna + separacion) * 2, 98, anchoColumna);

                //Tercera fila: direccion amplia y contraseña.
                lblDireccion.Left = interior;
                lblDireccion.Top = 166;
                txtDireccion.Left = interior;
                txtDireccion.Top = 190;
                txtDireccion.Width = (anchoColumna * 2) + separacion;
                txtDireccion.Height = 46;

                AjustarCampo(lblClave, txtClave,
                    interior + (anchoColumna + separacion) * 2, 166, anchoColumna);
                gbProveedor.Height = 250;
            }
            else
            {
                //Primera fila: nombre y apellidos.
                AjustarCampo(lblNombre, txtNombre, interior, 30, anchoColumna);
                AjustarCampo(lblApellidos, txtApellidos,
                    interior + anchoColumna + separacion, 30, anchoColumna);

                //Segunda fila: telefono y correo.
                AjustarCampo(lblTelefono, txtTelefono, interior, 92, anchoColumna);
                AjustarCampo(lblCorreo, txtCorreo,
                    interior + anchoColumna + separacion, 92, anchoColumna);

                //Tercera fila: rol y nombre de usuario.
                AjustarCampo(lblRol, cmbRol, interior, 154, anchoColumna);
                AjustarCampo(lblNombreUsuario, txtNombreUsuario,
                    interior + anchoColumna + separacion, 154, anchoColumna);

                //Cuarta fila: direccion y contraseña.
                lblDireccion.Left = interior;
                lblDireccion.Top = 216;
                txtDireccion.Left = interior;
                txtDireccion.Top = 240;
                txtDireccion.Width = anchoColumna;
                txtDireccion.Height = 42;

                AjustarCampo(lblClave, txtClave,
                    interior + anchoColumna + separacion, 216, anchoColumna);
                gbProveedor.Height = 300;
            }

            //Botones de acciones.
            int yBotones = gbProveedor.Bottom + 10;
            Button[] botones =
            {
                btnGuardar, btnModificar, btnEliminar, btnLimpiar, btnVolver
            };

            int espacioBoton = 8;
            int anchoBoton = Math.Min(120,
                (ancho - (margen * 2) - (espacioBoton * (botones.Length - 1))) / botones.Length);
            anchoBoton = Math.Max(88, anchoBoton);
            int anchoTotal = (anchoBoton * botones.Length) +
                             (espacioBoton * (botones.Length - 1));
            int inicioBotones = Math.Max(8, (ancho - anchoTotal) / 2);

            foreach (Button boton in botones)
            {
                boton.Size = new Size(anchoBoton, 40);
                boton.Top = yBotones;
                boton.Left = inicioBotones;
                inicioBotones += anchoBoton + espacioBoton;
            }

            //Busqueda a la izquierda y filtro de inactivos a la derecha.
            int yBusqueda = yBotones + 48;
            btnBuscar.Size = new Size(100, 36);
            txtBuscar.Size = new Size(Math.Min(240, Math.Max(130, ancho / 3)), 32);
            btnBuscar.Left = margen;
            txtBuscar.Left = btnBuscar.Right + 8;
            btnBuscar.Top = yBusqueda;
            txtBuscar.Top = yBusqueda + 2;

            chkEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkEstado.Left = ancho - chkEstado.Width - margen;
            chkEstado.Top = yBusqueda + 5;

            //La tabla utiliza el espacio vertical restante.
            dgvProveedores.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                    AnchorStyles.Left | AnchorStyles.Right;
            dgvProveedores.Left = margen;
            dgvProveedores.Top = yBusqueda + 44;
            dgvProveedores.Width = Math.Max(250, ancho - (margen * 2));
            dgvProveedores.Height = Math.Max(80, alto - dgvProveedores.Top - 150);
            dgvProveedores.ScrollBars = ScrollBars.Both;
        }

        //Ubicar una etiqueta y su campo asociado.
        private void AjustarCampo(Label etiqueta, Control campo, int x, int y, int ancho)
        {
            etiqueta.Left = x;
            etiqueta.Top = y;
            campo.Left = x;
            campo.Top = y + 24;
            campo.Width = Math.Max(100, ancho);
        }

        //Configurar estilo y legibilidad de la tabla.
        private void ConfigurarEstiloTabla()
        {
            Color colorTexto = Utilidades.TextoPrincipal;

            dgvProveedores.EnableHeadersVisualStyles = false;
            dgvProveedores.DefaultCellStyle.ForeColor = colorTexto;
            dgvProveedores.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProveedores.RowsDefaultCellStyle.ForeColor = colorTexto;
            dgvProveedores.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgvProveedores.AlternatingRowsDefaultCellStyle.ForeColor = colorTexto;
            dgvProveedores.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgvProveedores.ColumnHeadersDefaultCellStyle.ForeColor = colorTexto;
            dgvProveedores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 230, 241);
            dgvProveedores.RowHeadersDefaultCellStyle.ForeColor = colorTexto;
            //Distribuir las columnas en todo el ancho disponible de la tabla.
            //Los pesos conservan proporciones razonables al maximizar la ventana.
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.ScrollBars = ScrollBars.Both;

            if (dgvProveedores.Columns.Contains("Id"))
                dgvProveedores.Columns["Id"].Visible = false;

            if (dgvProveedores.Columns.Contains("Nombre"))
                dgvProveedores.Columns["Nombre"].FillWeight = 95;
            if (dgvProveedores.Columns.Contains("Apellidos"))
                dgvProveedores.Columns["Apellidos"].FillWeight = 115;
            if (dgvProveedores.Columns.Contains("Telefono"))
            {
                dgvProveedores.Columns["Telefono"].HeaderText = "Teléfono";
                dgvProveedores.Columns["Telefono"].FillWeight = 85;
            }
            if (dgvProveedores.Columns.Contains("Correo"))
                dgvProveedores.Columns["Correo"].FillWeight = 130;
            if (dgvProveedores.Columns.Contains("Direccion"))
            {
                dgvProveedores.Columns["Direccion"].HeaderText = "Dirección";
                dgvProveedores.Columns["Direccion"].FillWeight = 115;
            }
            if (dgvProveedores.Columns.Contains("Rol"))
                dgvProveedores.Columns["Rol"].FillWeight = 90;
            if (dgvProveedores.Columns.Contains("NombreUsuario"))
            {
                dgvProveedores.Columns["NombreUsuario"].HeaderText = "Usuario";
                dgvProveedores.Columns["NombreUsuario"].FillWeight = 90;
            }
            if (dgvProveedores.Columns.Contains("FechaIngreso"))
            {
                dgvProveedores.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
                dgvProveedores.Columns["FechaIngreso"].FillWeight = 115;
            }
            if (dgvProveedores.Columns.Contains("Activo"))
            {
                DataGridViewColumn columnaActivo = dgvProveedores.Columns["Activo"];
                columnaActivo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columnaActivo.Width = 65;
                columnaActivo.MinimumWidth = 65;
                columnaActivo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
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
                ConfigurarEstiloTabla();
                ConfigurarDisenoResponsivo();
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
                ConfigurarEstiloTabla();
                ConfigurarDisenoResponsivo();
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

            //No permitir utilizar usuarios que ya fueron eliminados.
            if (!usuario.Activo)
            {
                btnLimpiar_Click(sender, EventArgs.Empty);

                MessageBox.Show(
                    "Este registro está eliminado y no se puede usar",
                    "Usuario inactivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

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

            try
            {
                //Verificar nuevamente el estado antes de modificar.
                Usuario? usuarioActualizado = usuarioServicio.ListarUsuarios()
                    .FirstOrDefault(u => u.Id == idUsuarioSeleccionado);

                if (usuarioActualizado == null || !usuarioActualizado.Activo)
                {
                    idUsuarioSeleccionado = 0;
                    btnLimpiar_Click(sender, EventArgs.Empty);

                    MessageBox.Show(
                        "Este registro está eliminado y no se puede usar",
                        "Usuario inactivo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (!ValidarCampos())
                    return;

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
