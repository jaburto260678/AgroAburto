
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using AgroAburto.Negocio.Servicios;
using AgroAburto.Entidades;

namespace AgroAburto.Presentacion
{
    public partial class FrmProveedores : Form
    {
        //Instancia del servicio de proveedores.
        private readonly ProveedorServicio proveedorServicio = new ProveedorServicio();

        //Variable para guardar el ID.
        private int idProveedorSeleccionado = 0;

        private Usuario? usuarioActual;
        private string rolUsuario = "SinRol";

        //Constructor.
        public FrmProveedores() : this(null)
        {
        }

        public FrmProveedores(Usuario? usuario)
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

            //Conecta seleccion de proveedores.

            //Configurar categorias de productos.
            cmbTipoProducto.Items.AddRange(new object[]
            {
                "Fruta",
                "Hortaliza",
                "Tuberculo",
                "Grano"
            });

            cmbTipoProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoProducto.SelectedIndex = -1;

            //Configurar busqueda y filtros sin duplicar eventos.
            ConfigurarBusqueda();

            //Configurar distribucion adaptable al tamaño del panel.
            ConfigurarDisenoResponsivo();
            this.Resize += (s, e) => ConfigurarDisenoResponsivo();

            ConfigurarPermisos();
        }

        //Configurar busqueda de proveedores.
        private void ConfigurarBusqueda()
        {
            btnBuscar.BackColor = Color.FromArgb(121, 82, 160);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;

            Action actualizar = () =>
                BuscarProveedores(txtBuscar.Text.Trim(), chkEstado.Checked);

            txtBuscar.TextChanged += (s, e) => actualizar();
            chkEstado.CheckedChanged += (s, e) => actualizar();
            btnBuscar.Click += (s, e) => actualizar();
        }

        //Organizar el formulario para mostrarlo dentro de pnlContenido.
        private void ConfigurarDisenoResponsivo()
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;
            int margen = 14;
            int anchoContenido = Math.Max(300, ancho - (margen * 2));

            //Desactivar el desplazamiento del formulario.
            AutoScroll = false;

            //Configurar encabezado.
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 58;
            lblTitulo.Left = Math.Max(8, (ancho - lblTitulo.Width) / 2);
            lblTitulo.Top = 8;
            lblTitulo.ForeColor = Color.White;
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Left = Math.Max(8, ancho - lblUsuario.Width - margen);
            lblUsuario.Top = 18;
            lblUsuario.ForeColor = Color.White;

            //Configurar campos del proveedor.
            gbProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbProveedor.Left = margen;
            gbProveedor.Top = pnlEncabezado.Bottom + 10;
            gbProveedor.Width = anchoContenido;

            int espacio = 12;
            bool tresColumnas = anchoContenido >= 650;
            int columnas = tresColumnas ? 3 : 2;
            int anchoCampo = (anchoContenido - 28 - (espacio * (columnas - 1))) / columnas;
            int x1 = 14;
            int x2 = x1 + anchoCampo + espacio;
            int x3 = x2 + anchoCampo + espacio;

            if (tresColumnas)
            {
                ConfigurarCampo(lblNombre, txtNombre, x1, 30, anchoCampo);
                ConfigurarCampo(lblApellidos, txtApellidos, x2, 30, anchoCampo);
                ConfigurarCampo(lblTelefono, txtTelefono, x3, 30, anchoCampo);

                ConfigurarCampo(lblCorreo, txtCorreo, x1, 104, anchoCampo);
                ConfigurarCampo(lblTipo, cmbTipoProducto, x2, 104, anchoCampo);
                ConfigurarCampo(lblCedula, txtCedulaJuridica, x3, 104, anchoCampo);

                lblDireccion.ForeColor = Color.Black;
                lblDireccion.Location = new Point(x1, 178);
                lblDireccion.AutoSize = true;
                txtDireccion.Location = new Point(x1, 204);
                txtDireccion.Size = new Size(anchoContenido - 28, 48);
                txtDireccion.Multiline = true;
                gbProveedor.Height = 270;
            }
            else
            {
                ConfigurarCampo(lblNombre, txtNombre, x1, 30, anchoCampo);
                ConfigurarCampo(lblApellidos, txtApellidos, x2, 30, anchoCampo);
                ConfigurarCampo(lblTelefono, txtTelefono, x1, 98, anchoCampo);
                ConfigurarCampo(lblCorreo, txtCorreo, x2, 98, anchoCampo);
                ConfigurarCampo(lblTipo, cmbTipoProducto, x1, 166, anchoCampo);
                ConfigurarCampo(lblCedula, txtCedulaJuridica, x2, 166, anchoCampo);

                lblDireccion.ForeColor = Color.Black;
                lblDireccion.Location = new Point(x1, 234);
                lblDireccion.AutoSize = true;
                txtDireccion.Location = new Point(x1, 260);
                txtDireccion.Size = new Size(anchoContenido - 28, 48);
                txtDireccion.Multiline = true;
                gbProveedor.Height = 326;
            }

            //Ajustar botones de mantenimiento.
            Button[] botones =
            {
                btnGuardar, btnModificar, btnEliminar, btnLimpiar, btnVolver
            };

            int anchoBoton = Math.Min(105, Math.Max(82, (anchoContenido - 32) / 5));
            int altoBoton = 38;
            int espacioBotones = 8;
            int anchoTotal = (anchoBoton * botones.Length) +
                             (espacioBotones * (botones.Length - 1));
            int inicioBotones = Math.Max(margen, (ancho - anchoTotal) / 2);
            int yBotones = gbProveedor.Bottom + 10;

            foreach (Button boton in botones)
            {
                boton.Size = new Size(anchoBoton, altoBoton);
                boton.Location = new Point(inicioBotones, yBotones);
                boton.ForeColor = Color.White;
                boton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                boton.Cursor = Cursors.Hand;
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
                inicioBotones += anchoBoton + espacioBotones;
            }

            //Mantener la busqueda a la izquierda y el filtro a la derecha.
            int yBusqueda = yBotones + altoBoton + 8;
            btnBuscar.Size = new Size(105, 36);
            btnBuscar.Location = new Point(margen, yBusqueda);
            txtBuscar.Location = new Point(btnBuscar.Right + 8, yBusqueda + 3);
            txtBuscar.Size = new Size(Math.Min(235, Math.Max(130, anchoContenido - 380)), 30);
            chkEstado.AutoSize = true;
            chkEstado.Location = new Point(
                Math.Max(margen, ancho - chkEstado.Width - margen),
                yBusqueda + 5);
            chkEstado.ForeColor = Color.Black;

            //La tabla conserva su ancho y deja espacio inferior para mostrar el fondo.
            dgvProveedores.Anchor = AnchorStyles.Top |
                                    AnchorStyles.Left |
                                    AnchorStyles.Right;
            dgvProveedores.Location = new Point(margen, yBusqueda + 44);
            dgvProveedores.Size = new Size(
                anchoContenido,
                Math.Max(90, alto - dgvProveedores.Top - 150));

            ConfigurarTabla();
        }

        //Configurar etiqueta y campo de entrada.
        private void ConfigurarCampo(Label etiqueta, Control campo, int x, int y, int anchoCampo)
        {
            etiqueta.ForeColor = Color.Black;
            etiqueta.AutoSize = true;
            etiqueta.Location = new Point(x, y);

            campo.Location = new Point(x, y + 25);
            campo.Width = anchoCampo;
            campo.Height = 30;
        }

        //Configurar apariencia y tamaño de la tabla.
        private void ConfigurarTabla()
        {
            try
            {
                dgvProveedores.ReadOnly = true;
                dgvProveedores.AllowUserToAddRows = false;
                dgvProveedores.AllowUserToDeleteRows = false;
                dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvProveedores.MultiSelect = false;
                dgvProveedores.RowHeadersVisible = false;
                dgvProveedores.ScrollBars = ScrollBars.Both;
                dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                //Configurar encabezados.
                dgvProveedores.EnableHeadersVisualStyles = false;
                dgvProveedores.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);
                dgvProveedores.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                //Mantener el texto de las filas en negro, incluso al seleccionarlas.
                dgvProveedores.DefaultCellStyle.ForeColor = Color.Black;
                dgvProveedores.RowsDefaultCellStyle.ForeColor = Color.Black;
                dgvProveedores.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                dgvProveedores.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvProveedores.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                dgvProveedores.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;

                //Ocultar ID.
                if (dgvProveedores.Columns.Contains("Id"))
                    dgvProveedores.Columns["Id"].Visible = false;

                //Configurar nombres de columnas.
                if (dgvProveedores.Columns.Contains("TipoProducto"))
                    dgvProveedores.Columns["TipoProducto"].HeaderText = "Tipo de producto";

                if (dgvProveedores.Columns.Contains("CedulaJuridica"))
                    dgvProveedores.Columns["CedulaJuridica"].HeaderText = "Cédula jurídica";

                if (dgvProveedores.Columns.Contains("FechaIngreso"))
                {
                    dgvProveedores.Columns["FechaIngreso"].HeaderText = "Fecha de ingreso";
                    dgvProveedores.Columns["FechaIngreso"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al configurar la lista de proveedores: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

        //Metodo para cargar proveedores en la lista.
        private void CargarProveedores()
        {
            try
            {
                dgvProveedores.DataSource = null;

                var proveedores = proveedorServicio.ListarProveedores();

                var lista = proveedores.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Apellidos,
                    p.Telefono,
                    p.Correo,
                    p.Direccion,
                    p.TipoProducto,
                    p.CedulaJuridica,
                    p.FechaIngreso,
                    p.Activo
                }).ToList();

                //Generar columnas automáticamente.
                dgvProveedores.AutoGenerateColumns = true;

                //Cargar lista de proveedores.
                dgvProveedores.DataSource = lista;

                //Configuracion encabezados y columnas.
                ConfigurarTabla();
            }
            catch (Exception ex)
            {
                //Mensaje de error al cargar datos
                MessageBox.Show(
                    "Error al cargar los proveedores: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para buscar proveedores.
        private void BuscarProveedores(string texto, bool mostrarInactivos = false)
        {
            try
            {
                var proveedores = proveedorServicio.ListarProveedores();

                var filtrados = proveedores
                    .Where(p => !mostrarInactivos || !p.Activo)
                    .Where(p =>
                        string.IsNullOrWhiteSpace(texto) ||
                        p.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        p.Apellidos.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        p.Telefono.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        p.TipoProducto.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        p.CedulaJuridica.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.Correo ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase)
                    )
                    .ToList();

                var lista = filtrados.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Apellidos,
                    p.Telefono,
                    p.Correo,
                    p.Direccion,
                    p.TipoProducto,
                    p.CedulaJuridica,
                    p.FechaIngreso,
                    p.Activo
                }).ToList();

                //Limpiar origen anterior.
                dgvProveedores.DataSource = null;

                //Cargar resultados.
                dgvProveedores.DataSource = lista;

                //Configuracion columnas.
                ConfigurarTabla();
            }
            catch (Exception ex)
            {
                //Mensaje de erroe al buscar
                MessageBox.Show(
                    "Error al buscar proveedores: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para validar los campos.
        private bool ValidarCampos()
        {
            //Validacion de campos generales.
            if (!Utilidades.ValidarCampoTexto(txtNombre,
                "Ingrese el nombre del proveedor"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtApellidos,
                "Ingrese los apellidos del proveedor"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtTelefono,
                "Ingrese el teléfono del proveedor"))
                return false;

            //Validar categorias del producto.
            if (!Utilidades.ValidarComboBox(cmbTipoProducto,
                "Seleccione una categoría de producto"))
                return false;

            //Validar cedula juridica.
            if (!Utilidades.ValidarCampoTexto(txtCedulaJuridica,
                "Ingrese la cédula jurídica"))
                return false;

            return true;
        }

        //Metodo para crear proveedor.
        private Proveedor CrearProveedor()
        {
            return new Proveedor(
                0,
                txtNombre.Text.Trim(),
                txtApellidos.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtCorreo.Text.Trim(),
                txtDireccion.Text.Trim(),
                DateTime.Now,
                true,
                cmbTipoProducto.Text.Trim(),
                txtCedulaJuridica.Text.Trim()
            );
        }

        //Metodo para guardar proveedor.
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            try
            {
                // Validar campos antes de guardar.
                if (!ValidarCampos())
                    return;

                // Crear objeto proveedor.
                Proveedor proveedor = CrearProveedor();

                // Registrar proveedor.
                proveedorServicio.RegistrarProveedor(proveedor);

                // Actualizar lista.
                CargarProveedores();

                // Mensaje de registro exitoso.
                MessageBox.Show(
                    "Proveedor registrado correctamente.",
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
                    "Error al registrar el proveedor: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para seleccionar proveedor de la lista.
        private void dgvProveedores_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            //Verificacion que se selecciono una fila.
            if (e.RowIndex < 0)
                return;

            //Obtener el ID del proveedor.
            int id = Convert.ToInt32(
                dgvProveedores.Rows[e.RowIndex].Cells["Id"].Value
            );

            //Traer el proveedor original.
            Proveedor? proveedor = proveedorServicio.ListarProveedores()
                .FirstOrDefault(p => p.Id == id);

            //Comprobar que se encontro.
            if (proveedor == null)
                return;

            //No permitir utilizar proveedores que ya fueron eliminados.
            if (!proveedor.Activo)
            {
                btnLimpiar_Click(sender, EventArgs.Empty);

                MessageBox.Show(
                    "Este registro está eliminado y no se puede usar",
                    "Proveedor inactivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            //Guardar el ID seleccionado.
            idProveedorSeleccionado = proveedor.Id;

            //Cargar datos generales.
            txtNombre.Text = proveedor.Nombre;
            txtApellidos.Text = proveedor.Apellidos;
            txtTelefono.Text = proveedor.Telefono;
            txtCorreo.Text = proveedor.Correo;
            txtDireccion.Text = proveedor.Direccion;

            //Cargar datos específicos.
            cmbTipoProducto.SelectedItem = proveedor.TipoProducto;
            txtCedulaJuridica.Text = proveedor.CedulaJuridica;
        }

        //Metodo para modificar proveedor.
        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            //Verificacion que exista un proveedor seleccionado.
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un proveedor de la lista para modificar.");
                return;
            }

            try
            {
                //Verificar nuevamente el estado antes de modificar.
                Proveedor? proveedorActual = proveedorServicio.ListarProveedores()
                    .FirstOrDefault(p => p.Id == idProveedorSeleccionado);

                if (proveedorActual == null || !proveedorActual.Activo)
                {
                    idProveedorSeleccionado = 0;
                    btnLimpiar_Click(sender, EventArgs.Empty);

                    MessageBox.Show(
                        "Este registro está eliminado y no se puede usar",
                        "Proveedor inactivo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                //Validar campos.
                if (!ValidarCampos())
                    return;

                //Creacion de objeto con los datos del formulario.
                Proveedor proveedor = CrearProveedor();

                //Asignar ID seleccionado.
                proveedor.Id = idProveedorSeleccionado;

                //Actualizacion proveedor.
                proveedorServicio.ActualizarProveedor(proveedor);

                //Actualizacion lista.
                CargarProveedores();

                //Mensaje de modificacion exitosa.
                MessageBox.Show("Proveedor modificado correctamente.");

                // Limpiar controles.
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                //Mensaje de erroe al modificar
                MessageBox.Show(
                    "Error al modificar el proveedor: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para desactivar proveedor.
        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            //Verificacion que exista un proveedor seleccionado.
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un proveedor de la lista para eliminar.");
                return;
            }

            //Solicitar confirmacion.
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar este proveedor?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.No)
                return;

            try
            {
                //Desactivacion proveedor logica de la base de datos.
                proveedorServicio.DesactivarProveedor(idProveedorSeleccionado);

                //Actualizacion lista.
                CargarProveedores();

                //Mensaje de operacion exitosa.
                MessageBox.Show("Proveedor eliminado correctamente.");

                //Limpiar controles.
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                //Mensaje de error en eliminacion logica
                MessageBox.Show(
                    "Error al eliminar el proveedor: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo para limpiar los campos del formulario.
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
                return;

            //Limpiar controles del GroupBox.
            Utilidades.LimpiarControles(gbProveedor);

            //Reiniciar proveedor seleccionado.
            idProveedorSeleccionado = 0;

            //Quitar seleccion de la lista.
            dgvProveedores.ClearSelection();

            //Dejar el ComboBox sin seleccion.
            cmbTipoProducto.SelectedIndex = -1;
        }

        //Metodo para volver al menu principal.
        private void btnVolver_Click(object? sender, EventArgs e)
        {
            Utilidades.VolverAlMenu(this);
        }

    }
}
