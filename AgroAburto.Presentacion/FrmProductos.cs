
using AgroAburto.Entidades;
using AgroAburto.Negocio.Servicios;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AgroAburto.Presentacion
{
    public partial class FrmProductos : Form
    {
        //Crear instancia del servicio de productos.
        private ProductoServicio productoServicio = new ProductoServicio();

        //Guardar el ID del producto seleccionado.
        private int idProductoSeleccionado = 0;

        //Usuario que inicio sesion.
        private Usuario? usuarioActual;

        //Rol del usuario.
        private string rolUsuario = "Administrador";

        //Constructor para el diseñador.
        public FrmProductos() : this(null)
        {
        }

        //Constructor que recibe el usuario autenticado.
        public FrmProductos(Usuario? usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;

            //Obtener el rol del usuario.
            if (usuarioActual != null)
            {
                rolUsuario = usuarioActual.Rol;
                //Mostrar usuario y rol.
                Utilidades.MostrarUsuario(lblUsuario, usuarioActual.NombreUsuario, usuarioActual.Rol);
            }
            else
            {
                //Ocultar la etiqueta cuando se abre desde el diseñador.
                lblUsuario.Visible = false;
            }

            //Leer textbox de búsqueda.
            Utilidades.ConfigurarBusqueda(
                btnBuscar,
                txtBuscar,
                this,
                checkBox: chkEstado,
                buscar: (texto, mostrarInactivos) =>
                    BuscarProductos(texto, mostrarInactivos)
            );

            //Desactivar el desplazamiento del formulario al mostrarse dentro del menu.
            this.AutoScroll = false;

            //Adaptar el diseño al tamaño disponible.
            this.Resize += (s, e) => ConfigurarDisenoResponsivo();
            pnlEncabezado.Resize += (s, e) => AjustarEncabezado();

            //Opciones de características en cmbCategoria.
            cmbCategoria.Items.Add("Fruta");
            cmbCategoria.Items.Add("Hortaliza");
            cmbCategoria.Items.Add("Tuberculo");
            cmbCategoria.Items.Add("Grano");
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;

            //Opciones de madurez.
            cmbMadurez.Items.Add("Verde");
            cmbMadurez.Items.Add("Medio");
            cmbMadurez.Items.Add("Maduro");
            cmbMadurez.DropDownStyle = ComboBoxStyle.DropDownList;

            //Configuración de medidas.
            cmbMedida.DropDownStyle = ComboBoxStyle.DropDownList;

            // Cargar características de la categoría al iniciar.
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            cmbCategoria_SelectedIndexChanged(null, EventArgs.Empty);

            //Fecha de vencimiento opcional.
            dtpFechaVencimiento.Visible = false;
            chkTieneVencimiento.CheckedChanged += chkTieneVencimiento_CheckedChanged;

            //Evitar fechas de ingreso posteriores al dia actual.
            dtpFechaIngreso.MaxDate = DateTime.Today;
            dtpFechaIngreso.ValueChanged += dtpFechaIngreso_ValueChanged;

            //Configurar permisos según el rol.
            ConfigurarPermisos();

            //Aplicar distribución adaptable inicial.
            ConfigurarDisenoResponsivo();
        }


        //Metodo para adaptar los controles al espacio disponible.
        private void ConfigurarDisenoResponsivo()
        {
            SuspendLayout();

            try
            {
                int ancho = ClientSize.Width;
                int alto = ClientSize.Height;

                if (ancho <= 0 || alto <= 0)
                    return;

                //Encabezado.
                pnlEncabezado.Height = 58;
                AjustarEncabezado();

                //Distribucion del formulario de datos generales.
                int margen = 12;
                int anchoGrupo = Math.Max(300, ancho - (margen * 2));
                int anchoInterior = anchoGrupo - 36;
                int separacionColumnas = 8;
                int anchoColumna = (anchoInterior - (separacionColumnas * 2)) / 3;
                int anchoCampo = Math.Max(100, anchoColumna - 6);

                int x1 = 18;
                int x2 = x1 + anchoColumna + separacionColumnas;
                int x3 = x2 + anchoColumna + separacionColumnas;

                int altoProducto = 252;
                int yProducto = pnlEncabezado.Bottom + 7;

                gbProducto.Dock = DockStyle.None;
                gbProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                gbProducto.Location = new Point(margen, yProducto);
                gbProducto.Size = new Size(anchoGrupo, altoProducto);
                gbProducto.ForeColor = Color.Black;

                //Primera fila.
                lblCodigo.Location = new Point(x1, 24);
                txtCodigo.Location = new Point(x1, 46);
                txtCodigo.Size = new Size(anchoCampo, 27);

                lblNombre.Location = new Point(x2, 24);
                txtNombre.Location = new Point(x2, 46);
                txtNombre.Size = new Size(anchoCampo, 27);

                lblCategoria.Location = new Point(x3, 24);
                cmbCategoria.Location = new Point(x3, 46);
                cmbCategoria.Size = new Size(anchoCampo, 27);

                //Segunda fila.
                lblPrecioVenta.Location = new Point(x1, 80);
                txtPrecioVenta.Location = new Point(x1, 102);
                txtPrecioVenta.Size = new Size(anchoCampo, 27);

                lblPrecioCompra.Location = new Point(x2, 80);
                txtPrecioCompra.Location = new Point(x2, 102);
                txtPrecioCompra.Size = new Size(anchoCampo, 27);

                lblStock.Location = new Point(x3, 80);
                txtStock.Location = new Point(x3, 102);
                txtStock.Size = new Size(anchoCampo, 27);

                //Tercera fila: fechas y opción de vencimiento.
                lblFechaIngreso.Location = new Point(x1, 136);
                dtpFechaIngreso.Location = new Point(x1, 158);
                dtpFechaIngreso.Size = new Size(anchoCampo, 27);

                chkTieneVencimiento.Location = new Point(x2, 161);
                chkTieneVencimiento.Size = new Size(anchoColumna, 27);
                chkTieneVencimiento.AutoSize = false;
                chkTieneVencimiento.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

                lblFechaVencimiento.Location = new Point(x3, 136);
                dtpFechaVencimiento.Location = new Point(x3, 158);
                dtpFechaVencimiento.Size = new Size(anchoCampo, 27);

                //Descripción.
                lblDescripcion.Location = new Point(x1, 190);
                txtDescripcion.Location = new Point(x1, 212);
                txtDescripcion.Size = new Size(anchoInterior, 31);
                txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                //Características específicas según el tipo de producto.
                int yCaracteristicas = gbProducto.Bottom + 7;
                int altoCaracteristicas = 78;

                gbCaracteristicas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                gbCaracteristicas.Location = new Point(margen, yCaracteristicas);
                gbCaracteristicas.Size = new Size(anchoGrupo, altoCaracteristicas);
                gbCaracteristicas.ForeColor = Color.Black;

                lblTipo.Location = new Point(x1, 19);
                txtTipo.Location = new Point(x1, 41);
                txtTipo.Size = new Size(anchoCampo, 27);

                lblMedida.Location = new Point(x2, 19);
                cmbMedida.Location = new Point(x2, 41);
                cmbMedida.Size = new Size(anchoCampo, 27);

                lblMadurez.Location = new Point(x3, 19);
                cmbMadurez.Location = new Point(x3, 41);
                cmbMadurez.Size = new Size(anchoCampo, 27);

                //Botones de acciones.
                int yBotones = gbCaracteristicas.Bottom + 8;
                int anchoBoton = Math.Min(108, Math.Max(90, (ancho - 64) / 5));
                int altoBoton = 38;
                int espacioBotones = 7;

                Button[] botones =
                {
                    btnGuardar,
                    btnModificar,
                    btnEliminar,
                    btnLimpiar,
                    btnVolver
                };

                int anchoTotalBotones =
                    (anchoBoton * botones.Length) +
                    (espacioBotones * (botones.Length - 1));
                int inicioBotones = Math.Max(8, (ancho - anchoTotalBotones) / 2);

                foreach (Button boton in botones)
                {
                    boton.Size = new Size(anchoBoton, altoBoton);
                    boton.Location = new Point(inicioBotones, yBotones);
                    boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    inicioBotones += anchoBoton + espacioBotones;
                }

                //Búsqueda y filtro de productos.
                int yBusqueda = yBotones + altoBoton + 8;
                btnBuscar.Location = new Point(margen, yBusqueda);
                btnBuscar.Size = new Size(100, 32);
                btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                int anchoBusqueda = Math.Min(240, Math.Max(140, ancho - 300));
                txtBuscar.Location = new Point(btnBuscar.Right + 8, yBusqueda);
                txtBuscar.Size = new Size(anchoBusqueda, 32);
                txtBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

                chkEstado.AutoSize = true;
                chkEstado.Location = new Point(
                    Math.Max(txtBuscar.Right + 12, ancho - chkEstado.Width - margen),
                    yBusqueda + 2);

                //Tabla: utiliza todo el espacio vertical restante.
                int yTabla = yBusqueda + 40;
                dgvProductos.Anchor = AnchorStyles.Top |
                                     AnchorStyles.Bottom |
                                     AnchorStyles.Left |
                                     AnchorStyles.Right;
                dgvProductos.Location = new Point(margen, yTabla);
                dgvProductos.Size = new Size(
                    anchoGrupo,
                    Math.Max(90, alto - yTabla - 150));
                dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvProductos.ScrollBars = ScrollBars.Both;
                dgvProductos.ReadOnly = true;
                dgvProductos.RowHeadersVisible = false;

                //Contraste uniforme en las etiquetas del formulario.
                Label[] etiquetas =
                {
                    lblCodigo, lblNombre, lblCategoria,
                    lblPrecioVenta, lblPrecioCompra, lblStock,
                    lblFechaIngreso, lblFechaVencimiento, lblDescripcion,
                    lblTipo, lblMedida, lblMadurez
                };

                foreach (Label etiqueta in etiquetas)
                    etiqueta.ForeColor = Color.Black;
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        //Metodo para ajustar título y usuario en el encabezado.
        private void AjustarEncabezado()
        {
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;

            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            lblUsuario.Left = Math.Max(
                8,
                pnlEncabezado.ClientSize.Width - lblUsuario.Width - 12);
            lblUsuario.Top = (pnlEncabezado.ClientSize.Height - lblUsuario.Height) / 2;
        }

        //Metodo configurar permisos segun el rol del usuario.
        private void ConfigurarPermisos()
        {
            bool esAdministrador = rolUsuario == "Administrador";
            bool esBodeguero = rolUsuario == "Bodeguero";

            bool puedeGestionar = esAdministrador || esBodeguero;

            // Registrar y modificar.
            btnGuardar.Enabled = puedeGestionar;
            btnModificar.Enabled = puedeGestionar;

            // Solo administrador puede eliminar.
            btnEliminar.Enabled = esAdministrador;

            // Permitir limpiar los campos.
            btnLimpiar.Enabled = true;
        }

        //Metodo ocultar o mostrar características según la categoría.
        private void cmbCategoria_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool esFruta = cmbCategoria.Text == "Fruta";

            Utilidades.MostrarControl(lblMadurez, esFruta);
            Utilidades.MostrarControl(cmbMadurez, esFruta);

            cmbMedida.Items.Clear();

            switch (cmbCategoria.Text)
            {
                case "Fruta":
                    cmbMedida.Items.AddRange(new object[]
                    {
                        "Kilogramo", "Unidad", "Caja"
                    });
                    break;

                case "Hortaliza":
                    cmbMedida.Items.AddRange(new object[]
                    {
                        "Kilogramo", "Ramo"
                    });
                    break;

                case "Tuberculo":
                    cmbMedida.Items.AddRange(new object[]
                    {
                        "Kilogramo", "Caja", "Saco"
                    });
                    break;

                case "Grano":
                    cmbMedida.Items.AddRange(new object[]
                    {
                        "Kilogramo", "Saco"
                    });
                    break;
            }

            cmbMedida.SelectedIndex = -1;
        }

        //Metodo mostrar u ocultar fecha de vencimiento.
        private void chkTieneVencimiento_CheckedChanged(object? sender, EventArgs e)
        {
            dtpFechaVencimiento.Visible = chkTieneVencimiento.Checked;

            if (chkTieneVencimiento.Checked)
            {
                dtpFechaVencimiento.MinDate = dtpFechaIngreso.Value.Date;

                if (dtpFechaVencimiento.Value.Date < dtpFechaIngreso.Value.Date)
                {
                    dtpFechaVencimiento.Value = dtpFechaIngreso.Value.Date;
                }
            }
        }

        //Metodo actualizar fecha mínima de vencimiento.
        private void dtpFechaIngreso_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpFechaIngreso.Value.Date <= dtpFechaVencimiento.MaxDate.Date)
            {
                dtpFechaVencimiento.MinDate = dtpFechaIngreso.Value.Date;
            }
        }

        //Metodo acciones de botones.
        private void btnVolver_Click(object sender, EventArgs e)
        {
            Utilidades.VolverAlMenu(this);
        }

        //Metodo limpiar.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Utilidades.LimpiarControles(gbProducto);
            Utilidades.LimpiarControles(gbCaracteristicas);

            chkTieneVencimiento.Checked = false;
            dtpFechaVencimiento.Value = DateTime.Today;
            dtpFechaVencimiento.Visible = false;

            cmbCategoria_SelectedIndexChanged(null, EventArgs.Empty);

            idProductoSeleccionado = 0;
        }

        //Metodo guardar.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador" && rolUsuario != "Bodeguero")
            {
                MessageBox.Show("No tiene permisos para registrar productos.");
                return;
            }

            try
            {
                if (!ValidarCampos())
                    return;

                Producto producto = CrearProductoBase();

                //Constructor de fruta.
                if (cmbCategoria.Text == "Fruta")
                {
                    Fruta fruta = new Fruta(
                        producto.Id,
                        producto.Codigo,
                        producto.Nombre,
                        producto.Descripcion,
                        producto.PrecioCompra,
                        producto.PrecioVenta,
                        producto.Stock,
                        producto.FechaIngreso,
                        producto.FechaVencimiento,
                        producto.Activo,
                        txtTipo.Text.Trim(),
                        cmbMadurez.Text,
                        cmbMedida.Text
                    );

                    productoServicio.RegistrarFruta(fruta);
                }
                //Constructor de hortaliza.
                else if (cmbCategoria.Text == "Hortaliza")
                {
                    Hortaliza hortaliza = new Hortaliza(
                        producto.Id,
                        producto.Codigo,
                        producto.Nombre,
                        producto.Descripcion,
                        producto.PrecioCompra,
                        producto.PrecioVenta,
                        producto.Stock,
                        producto.FechaIngreso,
                        producto.FechaVencimiento,
                        producto.Activo,
                        txtTipo.Text.Trim(),
                        cmbMedida.Text
                    );

                    productoServicio.RegistrarHortaliza(hortaliza);
                }
                //Constructor de tubérculo.
                else if (cmbCategoria.Text == "Tuberculo")
                {
                    Tuberculo tuberculo = new Tuberculo(
                        producto.Id,
                        producto.Codigo,
                        producto.Nombre,
                        producto.Descripcion,
                        producto.PrecioCompra,
                        producto.PrecioVenta,
                        producto.Stock,
                        producto.FechaIngreso,
                        producto.FechaVencimiento,
                        producto.Activo,
                        txtTipo.Text.Trim(),
                        cmbMedida.Text
                    );

                    productoServicio.RegistrarTuberculo(tuberculo);
                }
                //Constructor de grano.
                else if (cmbCategoria.Text == "Grano")
                {
                    Grano grano = new Grano(
                        producto.Id,
                        producto.Codigo,
                        producto.Nombre,
                        producto.Descripcion,
                        producto.PrecioCompra,
                        producto.PrecioVenta,
                        producto.Stock,
                        producto.FechaIngreso,
                        producto.FechaVencimiento,
                        producto.Activo,
                        txtTipo.Text.Trim(),
                        cmbMedida.Text
                    );

                    productoServicio.RegistrarGrano(grano);
                }

                CargarProductos();

                MessageBox.Show(
                    "Producto registrado correctamente.",
                    "AgroAburto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar producto: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo seleccionar producto de la lista.
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(
                dgvProductos.Rows[e.RowIndex].Cells["Id"].Value
            );

            Producto? producto = productoServicio.ListarProductos()
                .FirstOrDefault(p => p.Id == id);

            if (producto == null)
                return;

            //No permitir utilizar productos que ya fueron eliminados.
            if (!producto.Activo)
            {
                btnLimpiar_Click(sender, e);

                MessageBox.Show(
                    "Este registro está eliminado y no se puede usar",
                    "Producto inactivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            idProductoSeleccionado = producto.Id;

            // Cargar datos generales.
            txtCodigo.Text = producto.Codigo;
            txtNombre.Text = producto.Nombre;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecioCompra.Text = producto.PrecioCompra.ToString();
            txtPrecioVenta.Text = producto.PrecioVenta.ToString();
            txtStock.Text = producto.Stock.ToString();
            dtpFechaIngreso.Value = producto.FechaIngreso;

            // Cargar fecha de vencimiento.
            chkTieneVencimiento.Checked = producto.FechaVencimiento.HasValue;

            if (producto.FechaVencimiento.HasValue)
            {
                dtpFechaVencimiento.MinDate = producto.FechaIngreso.Date;
                dtpFechaVencimiento.Value = producto.FechaVencimiento.Value;
            }

            // Cargar características según la categoría.
            if (producto is Fruta fruta)
            {
                cmbCategoria.SelectedItem = "Fruta";
                txtTipo.Text = fruta.Tipo;
                cmbMadurez.SelectedItem = fruta.Madurez;
                cmbMedida.SelectedItem = fruta.Medida;
            }
            else if (producto is Hortaliza hortaliza)
            {
                cmbCategoria.SelectedItem = "Hortaliza";
                txtTipo.Text = hortaliza.Tipo;
                cmbMedida.SelectedItem = hortaliza.Medida;
            }
            else if (producto is Tuberculo tuberculo)
            {
                cmbCategoria.SelectedItem = "Tuberculo";
                txtTipo.Text = tuberculo.Tipo;
                cmbMedida.SelectedItem = tuberculo.Medida;
            }
            else if (producto is Grano grano)
            {
                cmbCategoria.SelectedItem = "Grano";
                txtTipo.Text = grano.Tipo;
                cmbMedida.SelectedItem = grano.Medida;
            }
        }

        //Metodo modificar.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador" && rolUsuario != "Bodeguero")
            {
                MessageBox.Show("No tiene permisos para modificar productos.");
                return;
            }

            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la lista para modificar.");
                return;
            }

            try
            {
                //Verificar nuevamente el estado antes de modificar.
                Producto? productoActual = productoServicio.ListarProductos()
                    .FirstOrDefault(p => p.Id == idProductoSeleccionado);

                if (productoActual == null || !productoActual.Activo)
                {
                    idProductoSeleccionado = 0;
                    btnLimpiar_Click(sender, e);

                    MessageBox.Show(
                        "Este registro está eliminado y no se puede usar",
                        "Producto inactivo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (!ValidarCampos())
                    return;

                Producto producto = CrearProductoBase();

                producto.Id = idProductoSeleccionado;

                switch (cmbCategoria.Text)
                {
                    case "Fruta":
                        producto = new Fruta(
                            producto.Id,
                            producto.Codigo,
                            producto.Nombre,
                            producto.Descripcion,
                            producto.PrecioCompra,
                            producto.PrecioVenta,
                            producto.Stock,
                            producto.FechaIngreso,
                            producto.FechaVencimiento,
                            producto.Activo,
                            txtTipo.Text.Trim(),
                            cmbMadurez.Text,
                            cmbMedida.Text
                        );
                        break;

                    case "Hortaliza":
                        producto = new Hortaliza(
                            producto.Id,
                            producto.Codigo,
                            producto.Nombre,
                            producto.Descripcion,
                            producto.PrecioCompra,
                            producto.PrecioVenta,
                            producto.Stock,
                            producto.FechaIngreso,
                            producto.FechaVencimiento,
                            producto.Activo,
                            txtTipo.Text.Trim(),
                            cmbMedida.Text
                        );
                        break;

                    case "Tuberculo":
                        producto = new Tuberculo(
                            producto.Id,
                            producto.Codigo,
                            producto.Nombre,
                            producto.Descripcion,
                            producto.PrecioCompra,
                            producto.PrecioVenta,
                            producto.Stock,
                            producto.FechaIngreso,
                            producto.FechaVencimiento,
                            producto.Activo,
                            txtTipo.Text.Trim(),
                            cmbMedida.Text
                        );
                        break;

                    case "Grano":
                        producto = new Grano(
                            producto.Id,
                            producto.Codigo,
                            producto.Nombre,
                            producto.Descripcion,
                            producto.PrecioCompra,
                            producto.PrecioVenta,
                            producto.Stock,
                            producto.FechaIngreso,
                            producto.FechaVencimiento,
                            producto.Activo,
                            txtTipo.Text.Trim(),
                            cmbMedida.Text
                        );
                        break;
                }

                productoServicio.ActualizarProducto(producto);

                CargarProductos();

                MessageBox.Show("Producto modificado correctamente.");

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el producto: " + ex.Message);
            }
        }

        //Metodo eliminar producto lógicamente.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rolUsuario != "Administrador")
            {
                MessageBox.Show("Solo el administrador puede eliminar productos.");
                return;
            }

            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la lista para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (respuesta == DialogResult.No)
                return;

            try
            {
                productoServicio.DesactivarProducto(idProductoSeleccionado);

                CargarProductos();

                MessageBox.Show("Producto eliminado correctamente.");

                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el producto: " + ex.Message);
            }
        }

        //Metodo crear los datos generales del producto.
        private Producto CrearProductoBase()
        {
            return new Producto(
                0,
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                txtDescripcion.Text.Trim(),
                Convert.ToDecimal(txtPrecioCompra.Text),
                Convert.ToDecimal(txtPrecioVenta.Text),
                Convert.ToDecimal(txtStock.Text),
                dtpFechaIngreso.Value,
                chkTieneVencimiento.Checked
                    ? dtpFechaVencimiento.Value
                    : null,
                true
            );
        }

        //Metodo cargar productos en la lista.
        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource = null;

                var productos = productoServicio.ListarProductos();

                var lista = productos.Select(p => new
                {
                    p.Id,
                    p.Codigo,
                    p.Nombre,
                    Tipo = p switch
                    {
                        Fruta f => f.Tipo,
                        Hortaliza h => h.Tipo,
                        Tuberculo t => t.Tipo,
                        Grano g => g.Tipo,
                        _ => ""
                    },
                    p.Descripcion,
                    p.PrecioCompra,
                    p.PrecioVenta,
                    p.Stock,
                    p.FechaIngreso,
                    p.FechaVencimiento,
                    p.Activo
                }).ToList();

                dgvProductos.DataSource = lista;

                Utilidades.ConfigurarColumnasProductos(dgvProductos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los productos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        //Metodo validar los campos.
        private bool ValidarCampos()
        {
            if (!Utilidades.ValidarCampoTexto(txtCodigo, "Ingrese el código del producto"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtNombre, "Ingrese el nombre del producto"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtPrecioCompra, "Ingrese el precio de compra"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtPrecioVenta, "Ingrese el precio de venta"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtStock, "Ingrese el stock del producto"))
                return false;

            if (!Utilidades.ValidarCampoTexto(txtTipo, "Ingrese el tipo de producto"))
                return false;

            if (!Utilidades.ValidarComboBox(cmbCategoria, "Seleccione una categoría"))
                return false;

            if (!Utilidades.ValidarComboBox(cmbMedida, "Seleccione una medida"))
                return false;

            if (cmbCategoria.Text == "Fruta")
            {
                if (!Utilidades.ValidarComboBox(cmbMadurez, "Seleccione la madurez"))
                    return false;
            }

            if (!Utilidades.ValidarNumeroPositivo(
                txtPrecioCompra,
                "El precio de compra debe ser un número mayor que cero"))
                return false;

            if (!Utilidades.ValidarNumeroPositivo(
                txtPrecioVenta,
                "El precio de venta debe ser un número mayor que cero"))
                return false;

            if (!Utilidades.ValidarNumeroNoNegativo(
                txtStock,
                "La cantidad debe ser un número igual o mayor que cero"))
                return false;

            if (chkTieneVencimiento.Checked)
            {
                if (!Utilidades.ValidarFechas(dtpFechaIngreso, dtpFechaVencimiento))
                    return false;
            }

            return true;
        }

        //Metodo buscar productos.
        private void BuscarProductos(string texto, bool mostrarInactivos = false)
        {
            try
            {
                var productos = productoServicio.ListarProductos();

                var filtrados = productos
                    .Where(p => mostrarInactivos ? !p.Activo : true)
                    .Where(p =>
                        string.IsNullOrWhiteSpace(texto) ||
                        p.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        p.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.Descripcion ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase)
                    )
                    .ToList();

                var lista = filtrados.Select(p => new
                {
                    p.Id,
                    p.Codigo,
                    p.Nombre,
                    Tipo = p switch
                    {
                        Fruta f => f.Tipo,
                        Hortaliza h => h.Tipo,
                        Tuberculo t => t.Tipo,
                        Grano g => g.Tipo,
                        _ => ""
                    },
                    p.Descripcion,
                    p.PrecioCompra,
                    p.PrecioVenta,
                    p.Stock,
                    p.FechaIngreso,
                    p.FechaVencimiento,
                    p.Activo
                }).ToList();

                dgvProductos.DataSource = null;
                dgvProductos.AutoGenerateColumns = true;
                dgvProductos.DataSource = lista;

                Utilidades.ConfigurarColumnasProductos(dgvProductos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar productos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void gbProducto_Enter(object sender, EventArgs e)
        {

        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {

        }
    }
}
