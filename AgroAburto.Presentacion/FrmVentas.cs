
using AgroAburto.Entidades;
using AgroAburto.Negocio.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace AgroAburto.Presentacion
{
    public partial class FrmVentas : Form
    {
        //Usuario que utiliza el formulario.
        private Usuario? usuarioActual;
        //Rol de Usuario
        private string rolUsuario = "SinRol";
        //Factura seleccionada para modificar.
        private Venta? ventaSeleccionada = null;
        //Cantidades originales de los productos de la factura.
        private Dictionary<int, decimal> cantidadesOriginales = new Dictionary<int, decimal>();
        //Detalle y cliente originales para detectar cambios sin guardar.
        private List<(int ProductoId, decimal Cantidad, decimal PrecioUnitario, decimal Subtotal)> detalleOriginalFactura = new List<(int, decimal, decimal, decimal)>();
        private int? clienteOriginalId = null;

        //Instancias de los servicios.
        private readonly ClienteServicio clienteServicio = new ClienteServicio();
        private readonly ProductoServicio productoServicio = new ProductoServicio();
        private readonly VentaServicio ventaServicio = new VentaServicio();

        //Listas para almacenar los datos.
        private List<Cliente> listaClientes = new List<Cliente>();
        private List<Producto> listaProductos = new List<Producto>();

        //Lista que almacena los productos agregados a la venta.
        private List<DetalleVentas> listaDetalles = new List<DetalleVentas>();

        //Producto que se encuentra en edición.
        private int? productoEnEdicionId = null;

        //Constructor vacio del formulario
        public FrmVentas()
        {
            InitializeComponent();

            //Configurar el formulario
            ConfigurarFormulario();
        }

        //Constructor que recibe el usuario actual.
        public FrmVentas(Usuario usuario) : this()
        {
            usuarioActual = usuario;

            //Mostrar Usuario
            if (usuarioActual != null)
            {
                rolUsuario = usuarioActual.Rol;

                Utilidades.MostrarUsuario(
                    lblUsuario,
                    usuarioActual.NombreUsuario,
                    usuarioActual.Rol);
                AjustarEncabezado();
            }
            else
            {
                lblUsuario.Visible = false;
            }

            //Configurar permisos del usuario.
            ConfigurarPermisos();

            // Eventos de selección.
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            btnAgregar.Click += btnAgregar_Click;
            nudCantidad.ValueChanged -= nudCantidad_ValueChanged;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            dgvDetalleVenta.CellContentClick += dgvDetalleVenta_CellContentClick;
            btnAceptar.Click += btnAceptar_Click;
            btnVolver.Click += btnVolver_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnModificar.Click += btnModificarFactura_Click;
            btnEliminar.Click += btnEliminarFactura_Click;

            // Cargar clientes y productos al abrir.
            this.Load += FrmVentas_Load;
        }

        //Metodo para configurar el formulario
        private void ConfigurarFormulario()
        {
            //Configurar título del formulario
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 58;

            //Ajustar título y usuario cuando cambie el tamaño del encabezado.
            pnlEncabezado.Resize += (s, e) => AjustarEncabezado();

            //Centrar los GroupBox
            //Mantener centrados los GroupBox al cambiar el tamaño
            this.Resize += (s, e) => ConfigurarDisenoResponsivo();

            //Configurar DataGridView
            ConfigurarTablaDetalle();

            //Mantener centrada la tabla
            gbDetalleVenta.Resize += (s, e) =>
            {
                ConfigurarTablaDetalle();
            };

            //Configurar botones
            Utilidades.ConfigurarBotones(this,
                btnAceptar,
                btnModificar,
                btnBuscar,
                btnEliminar,
                btnLimpiar,
                btnVolver);

            //Aplicar a btnAgregar las características de btnAceptar
            btnAgregar.Size = btnAceptar.Size;
            btnAgregar.BackColor = btnAceptar.BackColor;
            btnAgregar.ForeColor = btnAceptar.ForeColor;
            btnAgregar.Font = btnAceptar.Font;
            btnAgregar.FlatStyle = btnAceptar.FlatStyle;
            btnAgregar.FlatAppearance.BorderSize =
            btnAceptar.FlatAppearance.BorderSize;
            btnAgregar.Cursor = btnAceptar.Cursor;

            //Restablecer restricciones de fecha
            dtpFechaVenta.MinDate = DateTimePicker.MinimumDateTime;
            dtpFechaVenta.MaxDate = DateTimePicker.MaximumDateTime;

            //Mostrar fecha actual
            dtpFechaVenta.Value = DateTime.Today;

            //Configurar campos de solo lectura
            txtNumeroVenta.ReadOnly = true;
            txtCedulaCliente.ReadOnly = true;
            txtTelefonoCliente.ReadOnly = true;
            txtCategoria.ReadOnly = true;
            txtPrecioVenta.ReadOnly = true;
            txtStockDisponible.ReadOnly = true;
            txtSubtotal.ReadOnly = true;
            txtIVA.ReadOnly = true;
            txtTotal.ReadOnly = true;

            //Configurar ComboBox
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;

            //Configurar cantidad
            nudCantidad.DecimalPlaces = 2;
            nudCantidad.Increment = 0.25M;
            nudCantidad.Minimum = 0.01M;

            //Configurar resumen de venta
            txtSubtotal.Text = "0.00";
            txtIVA.Text = "0.00";
            txtTotal.Text = "0.00";

            //Permitir desplazamiento cuando el formulario tenga poca altura.
            AutoScroll = false;
            ConfigurarDisenoResponsivo();
        }

        //Metodo para ajustar titulo y usuario dentro del encabezado.
        private void AjustarEncabezado()
        {
            if (pnlEncabezado == null || lblTitulo == null || lblUsuario == null)
                return;

            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;

            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            if (lblUsuario.Visible)
            {
                lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                lblUsuario.Left = Math.Max(
                    8,
                    pnlEncabezado.ClientSize.Width - lblUsuario.Width - 12);
                lblUsuario.Top =
                    (pnlEncabezado.ClientSize.Height - lblUsuario.Height) / 2;
            }
        }

        //Metodo que adapta los controles al tamaño del formulario.
        private void ConfigurarDisenoResponsivo()
        {
            if (pnlEncabezado == null || gbDatosVenta == null ||
                gbCliente == null || gbProductos == null ||
                gbDetalleVenta == null || gbResumenVenta == null)
                return;

            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;
            if (ancho <= 0 || alto <= 0)
                return;

            //Encabezado ocupa todo el ancho disponible.
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Height = 58;
            AjustarEncabezado();

            int margen = 10;
            int anchoGrupo = Math.Max(300, ancho - (margen * 2));
            int anchoInterior = anchoGrupo - 36;
            int separacion = 8;
            int anchoColumna = Math.Max(80, (anchoInterior - (separacion * 2)) / 3);
            int anchoCampo = Math.Max(80, anchoColumna - 6);
            int x1 = 18;
            int x2 = x1 + anchoColumna + separacion;
            int x3 = x2 + anchoColumna + separacion;

            // Datos generales de la venta.
            gbDatosVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbDatosVenta.Location = new Point(margen, pnlEncabezado.Bottom + 5);
            gbDatosVenta.Size = new Size(anchoGrupo, 76);
            gbDatosVenta.ForeColor = Color.Black;

            int anchoDosColumnas = Math.Max(100, (anchoInterior - 20) / 2);
            int xFecha = x1 + anchoDosColumnas + 20;
            lblNumeroVenta.Location = new Point(x1, 20);
            txtNumeroVenta.Location = new Point(x1, 42);
            txtNumeroVenta.Size = new Size(anchoDosColumnas, 26);
            lblFechaVenta.Location = new Point(xFecha, 20);
            dtpFechaVenta.Location = new Point(xFecha, 42);
            dtpFechaVenta.Size = new Size(anchoDosColumnas, 26);

            // Datos del cliente en tres columnas.
            gbCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbCliente.Location = new Point(margen, gbDatosVenta.Bottom + 5);
            gbCliente.Size = new Size(anchoGrupo, 82);
            gbCliente.ForeColor = Color.Black;

            AjustarCampo(lblCliente, cmbCliente, x1, 20, anchoCampo, 1F);
            AjustarCampo(lblTelefonoCliente, txtTelefonoCliente, x2, 20, anchoCampo, 1F);
            AjustarCampo(lblCedulaCliente, txtCedulaCliente, x3, 20, anchoCampo, 1F);

            // Selección de productos: tres columnas y dos filas compactas.
            gbProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbProductos.Location = new Point(margen, gbCliente.Bottom + 5);
            gbProductos.Size = new Size(anchoGrupo, 142);
            gbProductos.ForeColor = Color.Black;

            AjustarCampo(lblProducto, cmbProducto, x1, 19, anchoCampo, 1F);
            AjustarCampo(lblCategoria, txtCategoria, x2, 19, anchoCampo, 1F);
            AjustarCampo(lblStockDisponible, txtStockDisponible, x3, 19, anchoCampo, 1F);
            AjustarCampo(lblPrecioVenta, txtPrecioVenta, x1, 78, anchoCampo, 1F);
            AjustarCampo(lblCantidad, nudCantidad, x2, 78, anchoCampo, 1F);

            btnAgregar.Size = new Size(Math.Min(130, anchoCampo), 34);
            btnAgregar.Location = new Point(x3, 91);
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // Mantener el detalle compacto para que el resumen y los botones
            // queden visibles sin depender de que la ventana este maximizada.
            int yDetalle = gbProductos.Bottom + 6;
            int altoResumen = 82;
            int altoBotones = 38;
            int separacionVertical = 8;
            int espacioEntreResumenYBotones = 12;

            // Reservar espacio real para el resumen, sus campos y los botones.
            // El detalle se ajusta para que los botones no invadan el resumen.
            int espacioInferior = altoResumen + espacioEntreResumenYBotones +
                                  altoBotones + 12;
            int altoDetalle = Math.Min(270,
                Math.Max(160, alto - yDetalle - espacioInferior -
                         separacionVertical));

            int yResumen = yDetalle + altoDetalle + separacionVertical;
            int yBotones = yResumen + altoResumen + espacioEntreResumenYBotones;

            gbDetalleVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbDetalleVenta.Location = new Point(margen, yDetalle);
            gbDetalleVenta.Size = new Size(anchoGrupo, altoDetalle);
            gbDetalleVenta.ForeColor = Color.Black;

            // Resumen en una sola fila para evitar que ocupe demasiado alto.
            gbResumenVenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbResumenVenta.Location = new Point(margen, yResumen);
            gbResumenVenta.Size = new Size(anchoGrupo, altoResumen);
            gbResumenVenta.ForeColor = Color.Black;

            int espacioResumen = Math.Max(120, (anchoInterior - 24) / 3);
            int[] posicionesResumen = { 18, 18 + espacioResumen, 18 + (espacioResumen * 2) };
            Label[] etiquetasResumen = { lblSubtotal, lblIVA, lblTotal };
            TextBox[] camposResumen = { txtSubtotal, txtIVA, txtTotal };

            for (int i = 0; i < etiquetasResumen.Length; i++)
            {
                etiquetasResumen[i].Location = new Point(posicionesResumen[i], 25);
                camposResumen[i].Location = new Point(posicionesResumen[i], 46);
                camposResumen[i].Size = new Size(Math.Max(70, espacioResumen - 12), 25);
            }

            // Botones de acción alineados y con ancho flexible.
            Button[] botones =
            {
                btnAceptar, btnModificar, btnBuscar,
                btnEliminar, btnLimpiar, btnVolver
            };

            int espacioBotones = 6;
            int anchoBoton = Math.Max(70,
                Math.Min(150, (ancho - (margen * 2) - (espacioBotones * (botones.Length - 1))) / botones.Length));
            int anchoTotalBotones = (anchoBoton * botones.Length) +
                                    (espacioBotones * (botones.Length - 1));
            int inicioBotones = Math.Max(0, (ancho - anchoTotalBotones) / 2);

            foreach (Button boton in botones)
            {
                boton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                boton.Size = new Size(anchoBoton, 38);
                boton.Location = new Point(inicioBotones, yBotones);
                boton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                inicioBotones += anchoBoton + espacioBotones;
            }

            // Contraste de las etiquetas, manteniendo la apariencia de los otros módulos.
            Label[] etiquetas =
            {
                lblNumeroVenta, lblFechaVenta,
                lblCliente, lblTelefonoCliente, lblCedulaCliente,
                lblProducto, lblCategoria, lblStockDisponible,
                lblPrecioVenta, lblCantidad,
                lblSubtotal, lblIVA, lblTotal
            };

            foreach (Label etiqueta in etiquetas)
                etiqueta.ForeColor = Color.Black;

            AutoScroll = false;
            AutoScrollMinSize = Size.Empty;
            ConfigurarTablaDetalle();
        }

        //Metodo que ubica una etiqueta y su campo asociado.
        private void AjustarCampo(Label etiqueta, Control campo, int x, int y, int ancho, float factor)
        {
            int posicionX = (int)Math.Round(x * factor);
            etiqueta.Location = new Point(posicionX, y);
            campo.Location = new Point(posicionX, y + 22);
            campo.Width = Math.Max(80, (int)Math.Round(ancho * factor));
            campo.Height = 26;
        }

        //Metodo para configurar la tabla de detalles dentro del GroupBox.
        private void ConfigurarTablaDetalle()
        {

            //Forzar texto oscuro en las celdas y encabezados de la lista.
            dgvDetalleVenta.DefaultCellStyle.ForeColor = Color.Black;
            dgvDetalleVenta.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDetalleVenta.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            dgvDetalleVenta.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvDetalleVenta.RowsDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            dgvDetalleVenta.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvDetalleVenta.AlternatingRowsDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            dgvDetalleVenta.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDetalleVenta.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvDetalleVenta.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvDetalleVenta.Location = new Point(10, 30);

            dgvDetalleVenta.Size = new Size(
                Math.Max(100, gbDetalleVenta.ClientSize.Width - 20),
                Math.Max(60, gbDetalleVenta.ClientSize.Height - 40)
            );

            dgvDetalleVenta.AutoGenerateColumns = false;
            dgvDetalleVenta.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.RowHeadersVisible = false;
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AllowUserToDeleteRows = false;
            dgvDetalleVenta.AllowUserToResizeRows = false;
            dgvDetalleVenta.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.MultiSelect = false;


            dgvDetalleVenta.RowTemplate.Height = 30;

            //Crear las columnas solamente una vez.
            if (dgvDetalleVenta.Columns.Count == 0)
            {
                //Configurar columna del identificador del producto.
                DataGridViewTextBoxColumn columnaId = new DataGridViewTextBoxColumn();
                columnaId.Name = "ProductoId";
                columnaId.DataPropertyName = "ProductoId";
                columnaId.Visible = false;
                dgvDetalleVenta.Columns.Add(columnaId);

                //Configurar columna Producto.
                DataGridViewTextBoxColumn columnaProducto = new DataGridViewTextBoxColumn();
                columnaProducto.Name = "Producto";
                columnaProducto.DataPropertyName = "Producto";
                columnaProducto.HeaderText = "Producto";
                columnaProducto.FillWeight = 35;
                dgvDetalleVenta.Columns.Add(columnaProducto);

                //Configurar columna Cantidad.
                DataGridViewTextBoxColumn columnaCantidad = new DataGridViewTextBoxColumn();
                columnaCantidad.Name = "Cantidad";
                columnaCantidad.DataPropertyName = "Cantidad";
                columnaCantidad.HeaderText = "Cantidad";
                columnaCantidad.FillWeight = 15;
                columnaCantidad.DefaultCellStyle.Format = "N2";
                columnaCantidad.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dgvDetalleVenta.Columns.Add(columnaCantidad);

                //Configurar columna Precio unitario.
                DataGridViewTextBoxColumn columnaPrecio = new DataGridViewTextBoxColumn();
                columnaPrecio.Name = "PrecioUnitario";
                columnaPrecio.DataPropertyName = "PrecioUnitario";
                columnaPrecio.HeaderText = "Precio unitario";
                columnaPrecio.FillWeight = 25;
                columnaPrecio.DefaultCellStyle.Format = "N2";
                columnaPrecio.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dgvDetalleVenta.Columns.Add(columnaPrecio);

                //Configurar columna Subtotal.
                DataGridViewTextBoxColumn columnaSubtotal = new DataGridViewTextBoxColumn();
                columnaSubtotal.Name = "Subtotal";
                columnaSubtotal.DataPropertyName = "Subtotal";
                columnaSubtotal.HeaderText = "Subtotal";
                columnaSubtotal.FillWeight = 25;
                columnaSubtotal.DefaultCellStyle.Format = "N2";
                columnaSubtotal.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dgvDetalleVenta.Columns.Add(columnaSubtotal);

                //Configurar botón para modificar.
                DataGridViewButtonColumn columnaModificar = new DataGridViewButtonColumn();
                columnaModificar.Name = "btnModificarFila";
                columnaModificar.HeaderText = "";
                columnaModificar.Text = "✏";
                columnaModificar.UseColumnTextForButtonValue = true;
                columnaModificar.Width = 42;
                columnaModificar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columnaModificar.FlatStyle = FlatStyle.Flat;
                columnaModificar.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                dgvDetalleVenta.Columns.Add(columnaModificar);

                //Configurar botón para eliminar.
                DataGridViewButtonColumn columnaEliminar = new DataGridViewButtonColumn();
                columnaEliminar.Name = "btnEliminarFila";
                columnaEliminar.HeaderText = "";
                columnaEliminar.Text = "🗑";
                columnaEliminar.UseColumnTextForButtonValue = true;
                columnaEliminar.Width = 42;
                columnaEliminar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columnaEliminar.FlatStyle = FlatStyle.Flat;
                columnaEliminar.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                dgvDetalleVenta.Columns.Add(columnaEliminar);
            }
        }

        //Metodo para evento cuando cambia la cantidad del producto
        private void nudCantidad_ValueChanged(object? sender, EventArgs e)
        {
            //Actualizar el stock restante mientras se modifica una linea.
            if (productoEnEdicionId.HasValue &&
                cmbProducto.SelectedItem is Producto producto &&
                producto.Id == productoEnEdicionId.Value)
            {
                txtStockDisponible.Text =
                    CalcularStockRestante(producto).ToString("N2");
            }
        }

        //Metodo para cargar los clientes activos en el ComboBox.
        private void CargarClientes()
        {
            try
            {
                listaClientes = clienteServicio.ListarClientes()
                    .Where(c => c.Activo)
                    .ToList();

                cmbCliente.DataSource = null;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "Id";
                cmbCliente.DataSource = listaClientes;

                //Mostrar nombre y apellidos del cliente.
                cmbCliente.Format += (s, e) =>
                {
                    if (e.ListItem is Cliente cliente)
                        e.Value = cliente.Nombre + " " + cliente.Apellidos;
                };

                cmbCliente.SelectedIndex = -1;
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

        //Metodo para cargar los productos activos en el ComboBox.
        private void CargarProductos()
        {
            try
            {
                listaProductos = productoServicio.ListarProductos()
                    .Where(p => p.Activo)
                    .ToList();

                cmbProducto.DataSource = null;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "Id";
                cmbProducto.FormattingEnabled = true;

                //Mostrar el tipo especifico de cada producto.
                cmbProducto.Format -= cmbProducto_Format;
                cmbProducto.Format += cmbProducto_Format;

                cmbProducto.DataSource = listaProductos;

                cmbProducto.SelectedIndex = -1;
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

        //Metodo para cargar los datos iniciales del formulario.
        private void FrmVentas_Load(object? sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
            try
            {
                //Mostrar el siguiente numero provisional de venta.
                txtNumeroVenta.Text = ventaServicio.ObtenerSiguienteNumeroVenta();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al obtener el consecutivo de venta: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Metodo para mostrar los datos del cliente seleccionado.
        private void cmbCliente_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedItem is Cliente cliente)
            {
                txtTelefonoCliente.Text = cliente.Telefono;
                txtCedulaCliente.Text = cliente.Cedula;
            }
            else
            {
                txtTelefonoCliente.Clear();
                txtCedulaCliente.Clear();
            }
        }

        //Metodo para calcular las existencias disponibles del producto.
        private decimal CalcularStockDisponible(Producto producto)
        {
            //Obtiene la cantidad original de la factura, si existe.
            decimal cantidadOriginal = 0;

            if (ventaSeleccionada != null)
            {
                cantidadesOriginales.TryGetValue(
                    producto.Id,
                    out cantidadOriginal);
            }

            //Calcula las cantidades que ya estan comprometidas en el detalle.
            decimal cantidadComprometida;

            if (productoEnEdicionId.HasValue &&
                productoEnEdicionId.Value == producto.Id)
            {
                //Al modificar una linea, no descuenta la cantidad de esa misma linea.
                DetalleVentas? detalleEnEdicion = listaDetalles
                    .FirstOrDefault(d => d.Producto.Id == producto.Id);

                cantidadComprometida = listaDetalles
                    .Where(d => d.Producto.Id == producto.Id &&
                                !ReferenceEquals(d, detalleEnEdicion))
                    .Sum(d => d.Cantidad);
            }
            else
            {
                //Al agregar una cantidad, descuenta lo que ya esta en el detalle.
                cantidadComprometida = listaDetalles
                    .Where(d => d.Producto.Id == producto.Id)
                    .Sum(d => d.Cantidad);
            }

            //El stock real incluye lo que ya estaba reservado en la factura.
            return producto.Stock + cantidadOriginal - cantidadComprometida;
        }

        //Metodo para calcular el stock restante despues de reservar la cantidad en edicion.
        private decimal CalcularStockRestante(Producto producto)
        {
            decimal disponible = CalcularStockDisponible(producto);

            if (productoEnEdicionId.HasValue &&
                productoEnEdicionId.Value == producto.Id)
            {
                disponible -= nudCantidad.Value;
            }

            return Math.Max(0, disponible);
        }

        //Metodo para mostrar los datos del producto seleccionado.
        private void cmbProducto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is Producto producto)
            {
                txtPrecioVenta.Text = producto.PrecioVenta.ToString("N2");
                txtStockDisponible.Text = CalcularStockRestante(producto).ToString("N2");

                if (producto is Fruta)
                    txtCategoria.Text = "Fruta";
                else if (producto is Hortaliza)
                    txtCategoria.Text = "Hortaliza";
                else if (producto is Tuberculo)
                    txtCategoria.Text = "Tubérculo";
                else if (producto is Grano)
                    txtCategoria.Text = "Grano";
                else
                    txtCategoria.Clear();
            }
            else
            {
                txtPrecioVenta.Clear();
                txtStockDisponible.Clear();
                txtCategoria.Clear();
            }
        }

        //Metodo agrega un producto al detalle de la venta.
        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verifica que se haya seleccionado un producto.
                if (cmbProducto.SelectedItem is not Producto producto)
                {
                    MessageBox.Show("Debe seleccionar un producto.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Obtiene la cantidad indicada.
                decimal cantidad = nudCantidad.Value;

                if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor que cero.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Comprueba si se está modificando un producto existente.
                if (productoEnEdicionId.HasValue)
                {
                    //Busca el detalle que se desea modificar.
                    DetalleVentas? detalle = listaDetalles
                        .FirstOrDefault(d => d.Producto.Id == productoEnEdicionId.Value);

                    if (detalle == null)
                        return;

                    //Comprueba las existencias disponibles.
                    decimal disponible = CalcularStockDisponible(producto);

                    if (cantidad > disponible)
                    {
                        MessageBox.Show(
                            $"Existencias insuficientes. Disponibles: {disponible:N2}.",
                            "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //Actualiza la cantidad y el subtotal del producto.
                    detalle.Cantidad = cantidad;
                    detalle.Subtotal = Math.Round(
                        cantidad * detalle.PrecioUnitario, 2);

                    //Finaliza la edición.
                    productoEnEdicionId = null;
                    btnAgregar.Text = "Agregar";

                    //Limpia los datos del producto seleccionado.
                    cmbProducto.SelectedIndex = -1;
                    txtCategoria.Clear();
                    txtPrecioVenta.Clear();
                    txtStockDisponible.Clear();

                    //Restablece la cantidad.
                    nudCantidad.Value = nudCantidad.Minimum;

                    //Actualiza la tabla y los totales.
                    ActualizarDetalleVenta();

                    return;
                }

                //Comprueba las existencias disponibles.
                decimal disponibleAgregar = CalcularStockDisponible(producto);

                if (cantidad > disponibleAgregar)
                {
                    MessageBox.Show(
                        $"Existencias insuficientes. Disponibles: {disponibleAgregar:N2}.",
                        "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Calcula el subtotal del producto.
                decimal precio = producto.PrecioVenta;
                decimal subtotal = Math.Round(cantidad * precio, 2);

                //Busca si el producto ya está agregado.
                DetalleVentas? detalleExistente = listaDetalles
                    .FirstOrDefault(d => d.Producto.Id == producto.Id);

                if (detalleExistente != null)
                {
                    //Actualiza la cantidad y el subtotal existentes.
                    detalleExistente.Cantidad += cantidad;
                    detalleExistente.Subtotal = Math.Round(
                        detalleExistente.Cantidad * detalleExistente.PrecioUnitario, 2);
                }
                else
                {
                    //Crea un nuevo detalle de venta.
                    DetalleVentas nuevoDetalle = new DetalleVentas(
                        0,
                        ventaSeleccionada?.Id ?? 0,
                        producto,
                        cantidad,
                        precio,
                        subtotal
                    );

                    listaDetalles.Add(nuevoDetalle);
                }

                //Actualiza la tabla y los totales.
                ActualizarDetalleVenta();

                //Actualizar las existencias disponibles del producto seleccionado.
                txtStockDisponible.Text = CalcularStockDisponible(producto).ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el producto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Metodo modifica la tabla de detalles y calcula el impuesto de venta.
        private void ActualizarDetalleVenta()
        {
            //Muestra los productos agregados en el DataGridView.
            dgvDetalleVenta.DataSource = null;

            dgvDetalleVenta.DataSource = listaDetalles.Select(d => new
            {
                ProductoId = d.Producto.Id,
                Producto = ObtenerNombreProductoCompleto(d.Producto),
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal
            }).ToList();

            //Configura los encabezados de las columnas.
            if (dgvDetalleVenta.Columns.Count > 0)
            {
                dgvDetalleVenta.Columns["ProductoId"].Visible = false;

                dgvDetalleVenta.Columns["Producto"].HeaderText = "Producto";
                dgvDetalleVenta.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvDetalleVenta.Columns["PrecioUnitario"].HeaderText = "Precio unitario";
                dgvDetalleVenta.Columns["Subtotal"].HeaderText = "Subtotal";

                dgvDetalleVenta.Columns["Cantidad"].DefaultCellStyle.Format = "N2";
                dgvDetalleVenta.Columns["PrecioUnitario"].DefaultCellStyle.Format = "N2";
                dgvDetalleVenta.Columns["Subtotal"].DefaultCellStyle.Format = "N2";

                //Ajusta las columnas para ocupar todo el ancho de la tabla.
                dgvDetalleVenta.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                //Distribuye el espacio segun la importancia de cada columna.
                dgvDetalleVenta.Columns["Producto"].FillWeight = 35;
                dgvDetalleVenta.Columns["Cantidad"].FillWeight = 15;
                dgvDetalleVenta.Columns["PrecioUnitario"].FillWeight = 25;
                dgvDetalleVenta.Columns["Subtotal"].FillWeight = 25;

                //Alineacion de los valores numericos.
                dgvDetalleVenta.Columns["Cantidad"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvDetalleVenta.Columns["PrecioUnitario"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvDetalleVenta.Columns["Subtotal"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                //Ordenar las columnas del DataGridView.
                dgvDetalleVenta.Columns["Producto"].DisplayIndex = 0;
                dgvDetalleVenta.Columns["Cantidad"].DisplayIndex = 1;
                dgvDetalleVenta.Columns["PrecioUnitario"].DisplayIndex = 2;
                dgvDetalleVenta.Columns["Subtotal"].DisplayIndex = 3;
                dgvDetalleVenta.Columns["btnModificarFila"].DisplayIndex = 4;
                dgvDetalleVenta.Columns["btnEliminarFila"].DisplayIndex = 5;
            }

            //Calcula subtotal, IVA y total de la venta.
            decimal subtotalVenta = listaDetalles.Sum(d => d.Subtotal);
            decimal iva = Math.Round(subtotalVenta * 0.13m, 2);
            decimal total = subtotalVenta + iva;

            txtSubtotal.Text = subtotalVenta.ToString("N2");
            txtIVA.Text = iva.ToString("N2");
            txtTotal.Text = total.ToString("N2");
        }

        //Metodo para ejecutar las acciones de modificar y eliminar una linea.
        private void dgvDetalleVenta_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            int productoId = Convert.ToInt32(
                dgvDetalleVenta.Rows[e.RowIndex].Cells["ProductoId"].Value);

            DetalleVentas? detalle = listaDetalles
                .FirstOrDefault(d => d.Producto.Id == productoId);

            if (detalle == null)
                return;

            if (dgvDetalleVenta.Columns[e.ColumnIndex].Name == "btnModificarFila")
            {
                //Verifica que el producto siga disponible en la lista de productos activos.
                Producto? productoActual = listaProductos
                    .FirstOrDefault(p => p.Id == productoId);

                if (productoActual == null)
                {
                    MessageBox.Show(
                        "Este producto ya no está activo y no se puede modificar.",
                        "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Al seleccionar otra linea, se descarta la cantidad pendiente de la linea anterior.
                productoEnEdicionId = productoId;

                nudCantidad.Value = Math.Min(
                    Math.Max(detalle.Cantidad, nudCantidad.Minimum),
                    nudCantidad.Maximum);

                cmbProducto.SelectedItem = productoActual;

                //Mostrar el stock disponible para modificar la cantidad de esta linea.
                txtStockDisponible.Text =
                    CalcularStockDisponible(productoActual).ToString("N2");

                btnAgregar.Text = "Actualizar";
            }
            else if (dgvDetalleVenta.Columns[e.ColumnIndex].Name == "btnEliminarFila")
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Desea eliminar este producto del detalle de la venta?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    //Elimina el producto del detalle.
                    listaDetalles.Remove(detalle);

                    //Restablece el estado de edición.
                    productoEnEdicionId = null;
                    btnAgregar.Text = "Agregar";

                    //Limpia los datos del producto seleccionado.
                    cmbProducto.SelectedIndex = -1;
                    txtCategoria.Clear();
                    txtPrecioVenta.Clear();
                    txtStockDisponible.Clear();

                    //Restablece la cantidad.
                    nudCantidad.Value = nudCantidad.Minimum;

                    //Actualiza la tabla y los totales.
                    ActualizarDetalleVenta();
                }
            }
        }

        //Metodo para obtener el tipo especifico del producto.
        private string ObtenerTipoProducto(Producto producto)
        {
            return producto switch
            {
                Fruta fruta => fruta.Tipo,
                Hortaliza hortaliza => hortaliza.Tipo,
                Tuberculo tuberculo => tuberculo.Tipo,
                Grano grano => grano.Tipo,
                _ => producto.Nombre
            };
        }

        //Metodo para obtener el nombre y tipo especifico del producto.
        private string ObtenerNombreProductoCompleto(Producto producto)
        {
            string nombre = producto.Nombre;
            string tipo = ObtenerTipoProducto(producto);

            if (string.IsNullOrWhiteSpace(tipo) || tipo == nombre)
                return nombre;

            return $"{nombre} - {tipo}";
        }

        //Metodo para combinar y mostrar el nombre y tipo especifico del producto.
        private void cmbProducto_Format(object? sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is Producto producto)
                e.Value = ObtenerNombreProductoCompleto(producto);
        }

        //Metodo para limpiar el formulario despues de registrar una venta.
        private void LimpiarFormularioVenta()
        {
            //Limpia la lista de detalles.
            listaDetalles.Clear();

            //Restablece el cliente seleccionado.
            cmbCliente.SelectedIndex = -1;
            txtTelefonoCliente.Clear();
            txtCedulaCliente.Clear();

            //Limpia los datos del producto seleccionado.
            cmbProducto.SelectedIndex = -1;
            txtCategoria.Clear();
            txtPrecioVenta.Clear();
            txtStockDisponible.Clear();

            //Restablece la cantidad.
            nudCantidad.Value = nudCantidad.Minimum;

            //Restablece el estado de edición.
            productoEnEdicionId = null;
            btnAgregar.Text = "Agregar";

            //Restablecer la factura seleccionada.
            ventaSeleccionada = null;
            cantidadesOriginales.Clear();
            detalleOriginalFactura.Clear();
            clienteOriginalId = null;
            txtNumeroVenta.Clear();

            //Muestra la fecha actual.
            dtpFechaVenta.Value = DateTime.Today;

            //Actualiza los productos y sus existencias.
            CargarProductos();

            //Actualiza la tabla y los totales.
            ActualizarDetalleVenta();

            //Restablecer los permisos para una factura nueva.
            ConfigurarPermisos();
        }

        //Metodo para registrar la factura.
        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verifica que no se esté consultando una factura existente.
                if (ventaSeleccionada != null)
                {
                    MessageBox.Show(
                        "Está consultando una factura existente. Utilice Modificar para guardar los cambios o Limpiar para iniciar una nueva.",
                        "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que se haya seleccionado un cliente.
                if (cmbCliente.SelectedItem is not Cliente cliente)
                {
                    MessageBox.Show("Debe seleccionar un cliente.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que existan productos en la venta.
                if (listaDetalles.Count == 0)
                {
                    MessageBox.Show("Debe agregar productos a la venta.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que no exista una modificación pendiente.
                if (productoEnEdicionId.HasValue)
                {
                    MessageBox.Show(
                        "Debe finalizar la modificación del producto antes de registrar la factura.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que exista un numero provisional de factura.
                if (string.IsNullOrWhiteSpace(txtNumeroVenta.Text))
                {
                    MessageBox.Show("No se pudo obtener el consecutivo de la factura.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Calcula los totales de la factura.
                decimal subtotal = listaDetalles.Sum(d => d.Subtotal);
                decimal iva = Math.Round(subtotal * 0.13m, 2);
                decimal total = subtotal + iva;

                //Crea el objeto venta.
                Venta venta = new Venta(
                    0,
                    txtNumeroVenta.Text.Trim(),
                    dtpFechaVenta.Value.Date,
                    cliente,
                    subtotal,
                    iva,
                    total,
                    "Registrada"
                );

                //Registra la factura y sus detalles.
                ventaServicio.RegistrarVenta(venta, listaDetalles);

                //Obtiene el numero definitivo de la factura.
                string numeroRegistrado = venta.NumeroVenta;

                MessageBox.Show(
                    "La factura " + numeroRegistrado + " se registró correctamente.",
                    "Ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                //Limpia el formulario despues del registro.
                LimpiarFormularioVenta();

                //Consulta el siguiente numero provisional.
                try
                {
                    txtNumeroVenta.Text = ventaServicio.ObtenerSiguienteNumeroVenta();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "La factura se registró correctamente, pero no se pudo consultar el siguiente consecutivo: " + ex.Message,
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar la factura: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para modificar una factura registrada.
        private void btnModificarFactura_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verifica que exista una factura seleccionada.
                if (ventaSeleccionada == null)
                {
                    MessageBox.Show("Debe buscar y seleccionar una factura.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que el usuario tenga permisos para modificar facturas.
                if (rolUsuario != "Administrador" && rolUsuario != "Vendedor")
                    return;

                //Verifica que la factura se encuentre registrada.
                if (ventaSeleccionada.Estado != "Registrada")
                {
                    MessageBox.Show("No se pueden modificar facturas anuladas.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que no exista una modificación pendiente.
                if (productoEnEdicionId.HasValue)
                {
                    MessageBox.Show(
                        "Debe finalizar la modificación de la línea del producto.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica que se haya seleccionado un cliente.
                if (!Utilidades.ValidarComboBox(
                    cmbCliente, "Debe seleccionar un cliente."))
                    return;

                //Verifica que existan productos en la factura.
                if (listaDetalles.Count == 0)
                {
                    MessageBox.Show("La factura debe contener productos.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Obtiene el cliente seleccionado.
                Cliente cliente = (Cliente)cmbCliente.SelectedItem!;

                //Calcula los totales de la factura.
                decimal subtotal = listaDetalles.Sum(d => d.Subtotal);
                decimal iva = Math.Round(subtotal * 0.13m, 2);
                decimal total = subtotal + iva;

                //Crear la venta actualizada.
                Venta ventaActualizada = new Venta(
                    ventaSeleccionada.Id,
                    ventaSeleccionada.NumeroVenta,
                    ventaSeleccionada.FechaVenta,
                    cliente,
                    subtotal,
                    iva,
                    total,
                    ventaSeleccionada.Estado
                );

                //Actualizar la factura y sus detalles.
                ventaServicio.ActualizarVenta(
                    ventaActualizada,
                    listaDetalles);

                //Guardar la factura actualizada.
                ventaSeleccionada = ventaActualizada;

                //Actualizar los productos y sus existencias.
                CargarProductos();

                //Consultar nuevamente los detalles actualizados.
                List<DetalleVentas> detallesActualizados =
                    ventaServicio.ListarDetallesPorVenta(ventaActualizada.Id);

                listaDetalles.Clear();

                foreach (DetalleVentas detalle in detallesActualizados)
                {
                    //Utilizar el producto actualizado del ComboBox cuando exista.
                    Producto? productoActual = listaProductos
                        .FirstOrDefault(p => p.Id == detalle.Producto.Id);

                    if (productoActual != null)
                        detalle.Producto = productoActual;

                    listaDetalles.Add(detalle);
                }

                //Actualizar las cantidades originales.
                GuardarCantidadesOriginales();
                GuardarEstadoOriginalFactura();

                //Restablecer el estado de edición.
                productoEnEdicionId = null;
                btnAgregar.Text = "Agregar";

                //Limpiar los controles del producto.
                cmbProducto.SelectedIndex = -1;
                txtCategoria.Clear();
                txtPrecioVenta.Clear();
                txtStockDisponible.Clear();
                nudCantidad.Value = nudCantidad.Minimum;

                //Actualizar la tabla y los totales.
                ActualizarDetalleVenta();

                //Configurar nuevamente los permisos.
                ConfigurarPermisos(true, false);

                MessageBox.Show(
                    "La factura " + ventaActualizada.NumeroVenta +
                    " se modificó correctamente.",
                    "Ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                //Limpiar el formulario despues de modificar la factura.
                LimpiarFormularioVenta();

                //Consultar el siguiente numero provisional de venta.
                try
                {
                    txtNumeroVenta.Text = ventaServicio.ObtenerSiguienteNumeroVenta();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "La factura se modificó correctamente, pero no se pudo consultar el siguiente consecutivo: " + ex.Message,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al modificar la factura: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para volver al menu principal.
        private void btnVolver_Click(object? sender, EventArgs e)
        {
            Utilidades.VolverAlMenu(this);
        }

        //Metodo para limpiar los datos de la factura.
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verifica si existen datos que se puedan limpiar.
                bool hayDatos = listaDetalles.Count > 0 ||
                                cmbCliente.SelectedIndex >= 0 ||
                                cmbProducto.SelectedIndex >= 0 ||
                                productoEnEdicionId.HasValue;

                //Solicita confirmacion antes de limpiar.
                if (hayDatos)
                {
                    DialogResult respuesta = MessageBox.Show(
                        "¿Desea limpiar los datos de la factura actual?",
                        "Confirmar limpieza",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (respuesta != DialogResult.Yes)
                        return;
                }

                //Limpia la lista de detalles.
                listaDetalles.Clear();

                //Restablece el estado de edición.
                productoEnEdicionId = null;
                btnAgregar.Text = "Agregar";

                //Restablecer la factura seleccionada.
                ventaSeleccionada = null;
                cantidadesOriginales.Clear();
                detalleOriginalFactura.Clear();
                clienteOriginalId = null;

                //Restablece el cliente seleccionado.
                cmbCliente.SelectedIndex = -1;
                txtTelefonoCliente.Clear();
                txtCedulaCliente.Clear();

                //Limpia los datos del producto seleccionado.
                cmbProducto.SelectedIndex = -1;
                txtCategoria.Clear();
                txtPrecioVenta.Clear();
                txtStockDisponible.Clear();

                //Restablece la cantidad.
                nudCantidad.Value = nudCantidad.Minimum;

                //Restablece la fecha.
                dtpFechaVenta.Value = DateTime.Today;

                //Actualiza los productos y sus existencias.
                CargarProductos();

                //Actualiza la tabla y los totales.
                ActualizarDetalleVenta();

                //Restablecer los permisos para una factura nueva.
                ConfigurarPermisos();

                //Consulta el siguiente numero provisional.
                try
                {
                    txtNumeroVenta.Text = ventaServicio.ObtenerSiguienteNumeroVenta();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo actualizar el consecutivo: " + ex.Message,
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al limpiar el formulario: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para configurar los permisos segun el rol del usuario.
        private void ConfigurarPermisos(bool facturaCargada = false, bool facturaAnulada = false)
        {
            bool esAdministrador = rolUsuario == "Administrador";
            bool esVendedor = rolUsuario == "Vendedor";

            bool tieneAcceso = esAdministrador || esVendedor;

            //Permisos para registrar y administrar facturas.
            bool puedeRegistrar = tieneAcceso && !facturaCargada;
            bool puedeModificar = tieneAcceso && facturaCargada && !facturaAnulada;
            bool puedeEliminar = tieneAcceso && facturaCargada && !facturaAnulada;

            //Configurar botones principales.
            btnAceptar.Enabled = puedeRegistrar;
            btnBuscar.Enabled = tieneAcceso;
            btnModificar.Enabled = puedeModificar;
            btnEliminar.Enabled = puedeEliminar;
            btnLimpiar.Enabled = tieneAcceso;
            btnVolver.Enabled = true;

            //Configurar controles de la factura.
            cmbCliente.Enabled = puedeRegistrar || puedeModificar;
            cmbProducto.Enabled = puedeRegistrar || puedeModificar;
            nudCantidad.Enabled = puedeRegistrar || puedeModificar;
            btnAgregar.Enabled = puedeRegistrar || puedeModificar;

            //Impedir modificar el numero y la fecha de factura.
            txtNumeroVenta.ReadOnly = true;
            dtpFechaVenta.Enabled = false;

            //Configurar botones de las lineas del detalle.
            if (dgvDetalleVenta.Columns.Contains("btnModificarFila"))
                dgvDetalleVenta.Columns["btnModificarFila"].Visible =
                    puedeRegistrar || puedeModificar;

            if (dgvDetalleVenta.Columns.Contains("btnEliminarFila"))
                dgvDetalleVenta.Columns["btnEliminarFila"].Visible =
                    puedeRegistrar || puedeModificar;
        }

        //Metodo para abrir el formulario de busqueda de facturas.
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verifica si la factura actual tiene cambios sin guardar.
                if (HayCambiosPendientesFactura())
                {
                    DialogResult respuesta = MessageBox.Show(
                        "La factura actual tiene cambios que no se han guardado. Si continúa con la búsqueda, estos cambios se descartarán. ¿Desea salir de esta factura?",
                        "Cambios sin guardar",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (respuesta != DialogResult.Yes)
                        return;

                    //Recargar la factura desde la base de datos para descartar los cambios.
                    if (ventaSeleccionada != null)
                        CargarVentaSeleccionada(ventaSeleccionada);
                }

                using (FrmBuscarVentas formulario =
                    new FrmBuscarVentas(ventaServicio, usuarioActual))
                {
                    if (formulario.ShowDialog(this) == DialogResult.OK &&
                        formulario.VentaSeleccionada != null)
                    {
                        CargarVentaSeleccionada(
                            formulario.VentaSeleccionada);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al abrir la busqueda de facturas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para anular logicamente una factura y devolver el inventario.
        private void btnEliminarFactura_Click(object? sender, EventArgs e)
        {
            try
            {
                //Verificar que exista una factura seleccionada.
                if (ventaSeleccionada == null)
                {
                    MessageBox.Show(
                        "Debe buscar y seleccionar una factura para anular.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Verificar que la factura todavía esté registrada.
                if (ventaSeleccionada.Estado != "Registrada")
                {
                    MessageBox.Show(
                        "La factura seleccionada ya se encuentra anulada.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //No anular una factura si tiene cambios locales sin guardar.
                if (HayCambiosPendientesFactura())
                {
                    MessageBox.Show(
                        "La factura tiene cambios sin guardar. Descarte esos cambios o guarde la modificación antes de anularla.",
                        "Cambios pendientes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Solicitar confirmación antes de ejecutar la anulación lógica.
                DialogResult respuesta = MessageBox.Show(
                    $"La factura número {ventaSeleccionada.NumeroVenta} será anulada. ¿Desea continuar?",
                    "Anulación de factura",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                    return;

                //Ejecutar la anulación lógica mediante el servicio existente.
                ventaServicio.AnularVenta(ventaSeleccionada.Id);

                //Actualizar el estado local de la factura.
                ventaSeleccionada.Estado = "Anulada";

                //Actualizar las existencias que fueron devueltas al inventario.
                CargarProductos();

                //Deshabilitar modificación y nueva anulación para esta factura.
                ConfigurarPermisos(facturaCargada: true, facturaAnulada: true);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al anular la factura: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para cargar los datos de la factura seleccionada.
        private void CargarVentaSeleccionada(Venta venta)
        {
            try
            {
                //Guardar la factura seleccionada.
                ventaSeleccionada = venta;

                //Actualizar los productos y sus existencias.
                CargarProductos();

                //Consultar los detalles de la factura.
                List<DetalleVentas> detalles =
                    ventaServicio.ListarDetallesPorVenta(venta.Id);

                //Cargar los detalles de la factura.
                listaDetalles.Clear();

                foreach (DetalleVentas detalle in detalles)
                {
                    //Utilizar el producto actualizado del ComboBox cuando exista.
                    Producto? productoActual = listaProductos
                        .FirstOrDefault(p => p.Id == detalle.Producto.Id);

                    if (productoActual != null)
                        detalle.Producto = productoActual;

                    listaDetalles.Add(detalle);
                }

                //Guardar las cantidades originales.
                GuardarCantidadesOriginales();

                //Agregar el cliente si no se encuentra en la lista.
                if (!listaClientes.Any(c => c.Id == venta.Cliente.Id))
                    listaClientes.Add(venta.Cliente);

                //Mostrar los datos del cliente.
                cmbCliente.DataSource = null;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "Id";
                cmbCliente.DataSource = listaClientes;
                cmbCliente.SelectedValue = venta.Cliente.Id;

                //Mostrar los datos del cliente.
                txtTelefonoCliente.Text = venta.Cliente.Telefono;
                txtCedulaCliente.Text = venta.Cliente.Cedula;

                //Mostrar los datos generales de la factura.
                txtNumeroVenta.Text = venta.NumeroVenta;
                dtpFechaVenta.Value = venta.FechaVenta;

                //Limpiar los datos del producto seleccionado.
                cmbProducto.SelectedIndex = -1;
                txtCategoria.Clear();
                txtPrecioVenta.Clear();
                txtStockDisponible.Clear();

                //Restablecer la cantidad.
                nudCantidad.Value = nudCantidad.Minimum;

                //Restablecer el estado de edición.
                productoEnEdicionId = null;
                btnAgregar.Text = "Agregar";

                //Guardar el estado original para detectar cambios posteriores.
                GuardarEstadoOriginalFactura();

                //Actualizar la tabla y los totales.
                ActualizarDetalleVenta();

                //Configurar los permisos segun el estado de la factura.
                ConfigurarPermisos(true, venta.Estado == "Anulada");
            }
            catch (Exception ex)
            {
                //Si falla la carga, descartar el estado parcial de la selección.
                ventaSeleccionada = null;
                cantidadesOriginales.Clear();
                detalleOriginalFactura.Clear();
                clienteOriginalId = null;

                MessageBox.Show(
                    "Error al cargar la factura: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para guardar las cantidades originales de la factura.
        private void GuardarCantidadesOriginales()
        {
            cantidadesOriginales.Clear();

            foreach (DetalleVentas detalle in listaDetalles)
            {
                int productoId = detalle.Producto.Id;

                if (cantidadesOriginales.ContainsKey(productoId))
                {
                    cantidadesOriginales[productoId] += detalle.Cantidad;
                }
                else
                {
                    cantidadesOriginales.Add(
                        productoId,
                        detalle.Cantidad);
                }
            }
        }

        //Metodo para guardar el estado original de la factura.
        private void GuardarEstadoOriginalFactura()
        {
            detalleOriginalFactura = listaDetalles
                .Select(d => (
                    ProductoId: d.Producto.Id,
                    Cantidad: d.Cantidad,
                    PrecioUnitario: d.PrecioUnitario,
                    Subtotal: d.Subtotal))
                .OrderBy(d => d.ProductoId)
                .ToList();

            clienteOriginalId = (cmbCliente.SelectedItem as Cliente)?.Id;
        }

        //Metodo para verificar si existen cambios sin guardar en la factura.
        private bool HayCambiosPendientesFactura()
        {
            if (ventaSeleccionada == null)
                return false;

            //Una linea que se encuentra en edicion tambien es un cambio pendiente.
            if (productoEnEdicionId.HasValue)
                return true;

            int? clienteActualId = (cmbCliente.SelectedItem as Cliente)?.Id;

            if (clienteActualId != clienteOriginalId)
                return true;

            List<(int ProductoId, decimal Cantidad, decimal PrecioUnitario, decimal Subtotal)> estadoActual =
                listaDetalles
                    .Select(d => (
                        ProductoId: d.Producto.Id,
                        Cantidad: d.Cantidad,
                        PrecioUnitario: d.PrecioUnitario,
                        Subtotal: d.Subtotal))
                    .OrderBy(d => d.ProductoId)
                    .ToList();

            if (estadoActual.Count != detalleOriginalFactura.Count)
                return true;

            for (int i = 0; i < estadoActual.Count; i++)
            {
                if (estadoActual[i] != detalleOriginalFactura[i])
                    return true;
            }

            return false;
        }
    }
}
