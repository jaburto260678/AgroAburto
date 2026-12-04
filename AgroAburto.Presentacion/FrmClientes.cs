
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgroAburto.Negocio.Servicios;
using AgroAburto.Entidades;


namespace AgroAburto.Presentacion
{
    public partial class FrmClientes : Form
    {
        //Crear instancia del servicio de clientes
        private readonly ClienteServicio clienteServicio = new ClienteServicio();
        //Variable para guardar el ID del cliente seleccionado.
        private int idClienteSeleccionado = 0;

        private Usuario? usuarioActual;
        private string rolUsuario = "SinRol";

        //Constructor
        public FrmClientes() : this(null)
        {
        }

        public FrmClientes(Usuario? usuario)
        {
            InitializeComponent();

            //Unificar el color del texto de las etiquetas y conservar
            //el texto blanco del encabezado.
            ConfigurarColores();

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

            ConfigurarPermisos();

            //Conecta selección de clientes.

            //Leer textbox de busqueda.
            Utilidades.ConfigurarBusqueda(btnBuscar, txtBuscar, this, checkBox: chkEstado, buscar: (texto, mostrarInactivos) => BuscarClientes(texto, mostrarInactivos));

            //Opciones del tipo de cliente.
            cmbTipo.Items.Add("Persona Física");
            cmbTipo.Items.Add("Persona Jurídica");
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            //Configurar el DataGridView.
            Utilidades.ConfigurarDataGridView(dgvClientes, this);

            //Adaptar los controles al espacio disponible en pnlContenido.
            this.AutoScroll = false;
            this.Resize += (s, e) => ConfigurarDisenoResponsivo();
            pnlEncabezado.Resize += (s, e) =>
                Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            ConfigurarDisenoResponsivo();
        }

        //Metodo para configurar los colores de texto del formulario.
        private void ConfigurarColores()
        {
            Color colorTexto = Utilidades.TextoPrincipal;

            //Etiquetas de los campos.
            lblNombre.ForeColor = colorTexto;
            lblApellidos.ForeColor = colorTexto;
            lblTelefono.ForeColor = colorTexto;
            lblCorreo.ForeColor = colorTexto;
            lblTipo.ForeColor = colorTexto;
            lblCedula.ForeColor = colorTexto;
            lblDireccion.ForeColor = colorTexto;

            //Texto del filtro y titulo del grupo.
            chkEstado.ForeColor = colorTexto;
            gbCliente.ForeColor = colorTexto;

            //Asegurar que los datos de la lista se lean en negro.
            //La fila seleccionada conserva texto blanco para mantener el contraste.
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.DefaultCellStyle.ForeColor = colorTexto;
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvClientes.RowsDefaultCellStyle.ForeColor = colorTexto;
            dgvClientes.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgvClientes.AlternatingRowsDefaultCellStyle.ForeColor = colorTexto;
            dgvClientes.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = colorTexto;
            dgvClientes.RowHeadersDefaultCellStyle.ForeColor = colorTexto;

            //Conservar el texto blanco del encabezado verde.
            lblTitulo.ForeColor = Color.White;
            lblUsuario.ForeColor = Color.White;
        }

        //Metodo para adaptar el formulario al espacio del panel principal.
        private void ConfigurarDisenoResponsivo()
        {
            if (pnlEncabezado == null || gbCliente == null || dgvClientes == null)
                return;

            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;
            int margen = 18;

            //Encabezado.
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 58;
            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            //Mostrar usuario y rol a la derecha del encabezado.
            if (lblUsuario != null && lblUsuario.Visible)
            {
                lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                lblUsuario.Left = pnlEncabezado.ClientSize.Width - lblUsuario.Width - 14;
                lblUsuario.Top = (pnlEncabezado.Height - lblUsuario.Height) / 2;
            }

            //Panel de datos generales.
            gbCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbCliente.Left = margen;
            gbCliente.Top = pnlEncabezado.Bottom + 12;
            gbCliente.Width = Math.Max(300, ancho - (margen * 2));

            int interior = 18;
            int separacion = 14;
            bool tresColumnas = gbCliente.ClientSize.Width >= 660;
            int columnas = tresColumnas ? 3 : 2;
            int anchoColumna = (gbCliente.ClientSize.Width - (interior * 2) -
                                (separacion * (columnas - 1))) / columnas;

            //Primera fila: nombre, apellidos y teléfono.
            AjustarCampo(lblNombre, txtNombre, interior, 34, anchoColumna);
            AjustarCampo(lblApellidos, txtApellidos,
                interior + anchoColumna + separacion, 34, anchoColumna);

            if (tresColumnas)
            {
                AjustarCampo(lblTelefono, txtTelefono,
                    interior + (anchoColumna + separacion) * 2, 34, anchoColumna);

                //Segunda fila: correo, tipo y cédula.
                AjustarCampo(lblCorreo, txtCorreo, interior, 104, anchoColumna);
                AjustarCampo(lblTipo, cmbTipo,
                    interior + anchoColumna + separacion, 104, anchoColumna);
                AjustarCampo(lblCedula, txtCedula,
                    interior + (anchoColumna + separacion) * 2, 104, anchoColumna);
                lblDireccion.Left = interior;
                lblDireccion.Top = 174;
                txtDireccion.Left = interior;
                txtDireccion.Top = 198;
                txtDireccion.Width = gbCliente.ClientSize.Width - (interior * 2);
                txtDireccion.Height = 48;
                gbCliente.Height = 265;
            }
            else
            {
                AjustarCampo(lblTelefono, txtTelefono, interior, 104, anchoColumna);
                AjustarCampo(lblCorreo, txtCorreo,
                    interior + anchoColumna + separacion, 104, anchoColumna);
                AjustarCampo(lblTipo, cmbTipo, interior, 174, anchoColumna);
                AjustarCampo(lblCedula, txtCedula,
                    interior + anchoColumna + separacion, 174, anchoColumna);
                lblDireccion.Left = interior;
                lblDireccion.Top = 244;
                txtDireccion.Left = interior;
                txtDireccion.Top = 268;
                txtDireccion.Width = gbCliente.ClientSize.Width - (interior * 2);
                txtDireccion.Height = 50;
                gbCliente.Height = 335;
            }

            //Botones de acciones.
            int yBotones = gbCliente.Bottom + 10;
            Button[] botones =
            {
                btnGuardar, btnModificar, btnEliminar, btnLimpiar, btnVolver
            };

            Utilidades.ConfigurarBotones(this, botones);

            int espacioBoton = 8;
            int anchoBoton = Math.Min(120,
                (ancho - (margen * 2) - (espacioBoton * (botones.Length - 1))) / botones.Length);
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

            //Búsqueda y filtro de inactivos.
            int yBusqueda = yBotones + 48;
            btnBuscar.Size = new Size(100, 36);
            txtBuscar.Size = new Size(Math.Min(230, Math.Max(140, ancho / 3)), 32);
            //Mantener la búsqueda alineada a la izquierda, igual que Productos.
            btnBuscar.Left = margen;
            txtBuscar.Left = btnBuscar.Right + 8;
            btnBuscar.Top = yBusqueda;
            txtBuscar.Top = yBusqueda + 2;

            chkEstado.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkEstado.Left = ancho - chkEstado.Width - margen;
            chkEstado.Top = yBusqueda + 5;

            //La tabla utiliza todo el espacio vertical restante.
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                 AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.Left = margen;
            dgvClientes.Top = yBusqueda + 44;
            dgvClientes.Width = Math.Max(250, ancho - (margen * 2));
            dgvClientes.Height = Math.Max(80, alto - dgvClientes.Top - 150);
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ScrollBars = ScrollBars.Both;
        }

        //Metodo para ubicar una etiqueta y su control asociado.
        private void AjustarCampo(Label etiqueta, Control campo, int x, int y, int ancho)
        {
            etiqueta.Left = x;
            etiqueta.Top = y;
            campo.Left = x;
            campo.Top = y + 25;
            campo.Width = Math.Max(100, ancho);
        }

        private void ConfigurarPermisos()
        {
            bool esAdministrador = rolUsuario == "Administrador";
            bool esVendedor = rolUsuario == "Vendedor";
            bool puedeGestionar = esAdministrador || esVendedor;

            btnGuardar.Enabled = puedeGestionar;
            btnModificar.Enabled = puedeGestionar;
            btnEliminar.Enabled = esAdministrador;
            btnLimpiar.Enabled = true;
        }

        //Metodo cargar clientes en la lista.
        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = null;

                var clientes = clienteServicio.ListarClientes();

                var lista = clientes.Select(c => new
                {
                    c.Id,
                    c.Nombre,
                    c.Apellidos,
                    c.Telefono,
                    c.Correo,
                    c.Direccion,
                    c.Tipo,
                    c.Cedula,
                    c.FechaIngreso,
                    c.Activo
                }).ToList();

                // Generar columnas automáticamente.
                dgvClientes.AutoGenerateColumns = true;

                // Cargar lista de clientes.
                dgvClientes.DataSource = lista;

                // Ajustar la tabla al espacio disponible.
                ConfigurarDisenoResponsivo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los clientes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para buscar clientes.
        private void BuscarClientes(string texto, bool mostrarInactivos = false)
        {
            try
            {
                var clientes = clienteServicio.ListarClientes();

                var filtrados = clientes
                    .Where(c => !mostrarInactivos || !c.Activo)
                    .Where(c =>
                        string.IsNullOrWhiteSpace(texto) ||
                        c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        c.Apellidos.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        c.Telefono.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        c.Cedula.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (c.Correo ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase)
                    )
                    .ToList();

                var lista = filtrados.Select(c => new
                {
                    c.Id,
                    c.Nombre,
                    c.Apellidos,
                    c.Telefono,
                    c.Correo,
                    c.Direccion,
                    c.Tipo,
                    c.Cedula,
                    c.FechaIngreso,
                    c.Activo
                }).ToList();

                // Limpiar origen anterior.
                dgvClientes.DataSource = null;

                // Cargar resultados.
                dgvClientes.DataSource = lista;

                // Ajustar la tabla al espacio disponible.
                ConfigurarDisenoResponsivo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar clientes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para validar los campos.
        private bool ValidarCampos()
        {
            // Validar campos de texto obligatorios.
            if (!Utilidades.ValidarCampoTexto(txtNombre, "Ingrese el nombre del cliente"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtApellidos, "Ingrese los apellidos del cliente"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtTelefono, "Ingrese el teléfono del cliente"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtCedula, "Ingrese la cédula del cliente"))
                return false;

            // Validar selección del tipo de cliente.
            if (!Utilidades.ValidarComboBox(cmbTipo, "Seleccione el tipo de cliente"))
                return false;

            return true;
        }

        //Metodo para crear cliente
        private Cliente CrearCliente()
        {
            return new Cliente(
                0,
                txtNombre.Text.Trim(),
                txtApellidos.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtCorreo.Text.Trim(),
                txtDireccion.Text.Trim(),
                DateTime.Now,
                true,
                cmbTipo.Text,
                txtCedula.Text.Trim()
            );
        }

        //Metodo para guardar cliente.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador" && rolUsuario != "Vendedor")
                return;

            try
            {
                // Validar los campos antes de guardar.
                if (!ValidarCampos())
                    return;

                // Crear objeto cliente.
                Cliente cliente = CrearCliente();

                // Registrar cliente.
                clienteServicio.RegistrarCliente(cliente);

                // Actualizar la lista de clientes.
                CargarClientes();

                // Mensaje de registro exitoso.
                MessageBox.Show(
                    "Cliente registrado correctamente.",
                    "AgroAburto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Limpiar después de guardar.
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el cliente: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para seleccionar cliente de la lista.
        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Verificar que se seleccionó una fila.
            if (e.RowIndex < 0)
                return;

            // Obtener el ID del cliente.
            int id = Convert.ToInt32(
                dgvClientes.Rows[e.RowIndex].Cells["Id"].Value
            );

            // Traer el cliente original.
            Cliente? cliente = clienteServicio.ListarClientes()
                .FirstOrDefault(c => c.Id == id);

            // Comprobar que se encontró el cliente.
            if (cliente == null)
                return;

            // Impedir que se utilice un cliente inactivo.
            if (!cliente.Activo)
            {
                btnLimpiar_Click(this, EventArgs.Empty);

                MessageBox.Show(
                    "Este registro está eliminado y no se puede usar",
                    "Cliente inactivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Guardar el ID seleccionado.
            idClienteSeleccionado = cliente.Id;

            // Cargar datos generales.
            txtNombre.Text = cliente.Nombre;
            txtApellidos.Text = cliente.Apellidos;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            txtDireccion.Text = cliente.Direccion;

            // Cargar datos específicos.
            cmbTipo.SelectedItem = cliente.Tipo;
            txtCedula.Text = cliente.Cedula;
        }

        //Metodo modificar cliente.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador" && rolUsuario != "Vendedor")
                return;

            // Verificar que exista un cliente seleccionado.
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la lista para modificar.");
                return;
            }

            // Volver a consultar el cliente para confirmar que sigue activo.
            Cliente? clienteSeleccionado = clienteServicio.ListarClientes()
                .FirstOrDefault(c => c.Id == idClienteSeleccionado);

            if (clienteSeleccionado == null || !clienteSeleccionado.Activo)
            {
                idClienteSeleccionado = 0;
                btnLimpiar_Click(sender, EventArgs.Empty);

                MessageBox.Show(
                    "Este registro está eliminado y no se puede usar",
                    "Cliente inactivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Validar los campos antes de modificar.
            if (!ValidarCampos())
                return;

            try
            {
                // Crear objeto con los datos del formulario.
                Cliente cliente = CrearCliente();

                // Asignar el ID del cliente seleccionado.
                cliente.Id = idClienteSeleccionado;

                // Actualizar cliente.
                clienteServicio.ActualizarCliente(cliente);

                // Actualizar la lista de clientes.
                CargarClientes();

                // Mensaje de modificación exitosa.
                MessageBox.Show("Cliente modificado correctamente.");

                // Limpiar los controles.
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al modificar el cliente: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para eliminar cliente lógicamente.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            // Verificar que exista un cliente seleccionado.
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la lista para eliminar.");
                return;
            }

            // Solicitar confirmación.
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.No)
                return;

            try
            {
                // Desactivar cliente sin eliminarlo de la base de datos.
                clienteServicio.DesactivarCliente(idClienteSeleccionado);

                // Actualizar la lista.
                CargarClientes();

                // Mensaje de operación exitosa.
                MessageBox.Show("Cliente eliminado correctamente.");

                // Limpiar controles.
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar el cliente: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para limpiar los campos del formulario.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar los controles del GroupBox.
            Utilidades.LimpiarControles(gbCliente);

            // Reiniciar el cliente seleccionado.
            idClienteSeleccionado = 0;

            // Quitar selección del DataGridView.
            dgvClientes.ClearSelection();
        }

        //Metodo para volver al menu principal.
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Utilidades.VolverAlMenu(this);
        }

        //Evento que se ejecuta al cargar el formulario.
        //Se utiliza para inicializar controles, cargar información
        //y preparar la pantalla antes de que el usuario la utilice.

    }
}
