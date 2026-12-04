using AgroAburto.Entidades;
using AgroAburto.Negocio.Servicios;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AgroAburto.Presentacion
{
    public partial class FrmBuscarVentas : Form
    {
        //Instancia del servicio de ventas.
        private readonly VentaServicio ventaServicio;

        //Lista para almacenar las ventas encontradas.
        private List<Venta> listaVentas = new List<Venta>();

        //Venta seleccionada.
        public Venta? VentaSeleccionada { get; private set; }

        //Constructor del formulario.
        public FrmBuscarVentas(VentaServicio servicio, Usuario? usuario = null)
        {
            InitializeComponent();

            ventaServicio = servicio;

            //Mostrar usuario y rol.
            if (usuario != null)
            {
                Utilidades.MostrarUsuario(
                    lblUsuario,
                    usuario.NombreUsuario,
                    usuario.Rol);
            }
            else
            {
                lblUsuario.Visible = false;
            }

            //Configurar la tabla de ventas.
            ConfigurarTablaVentas();

            //Ocultar la tabla al iniciar el formulario.
            dgvVentas.Visible = false;

            //Configuración de búsqueda.
            Utilidades.ConfigurarBusqueda(
                btnBuscar,
                txtBuscar,
                this,
                checkBox: chkEstado,
                buscar: (texto, mostrarInactivos) =>
                    BuscarFacturas(texto, mostrarInactivos)
            );

            //Posicion del filtro.
            Utilidades.AlinearControlDerechaEnLinea(
                chkEstado,
                txtBuscar,
                240);

            //Aplicar configuración al cambiar el tamaño.
            this.Resize += (s, e) =>
            {
                try
                {
                    Utilidades.ConfigurarDataGridView(dgvVentas, this);

                    //Volver a aplicar el formato después de Utilidades.
                    AplicarEstiloTablaVentas();

                    dgvVentas.Left = (gbVentas.ClientSize.Width - dgvVentas.Width) / 2;
                    dgvVentas.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al ajustar la lista de ventas: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            //Evento para seleccionar una factura.
            dgvVentas.CellDoubleClick += dgvVentas_CellDoubleClick;
        }

        //Metodo para configurar la tabla de ventas.
        private void ConfigurarTablaVentas()
        {
            try
            {
                dgvVentas.AutoGenerateColumns = false;
                dgvVentas.ReadOnly = true;
                dgvVentas.AllowUserToAddRows = false;
                dgvVentas.AllowUserToDeleteRows = false;
                dgvVentas.AllowUserToResizeRows = false;

                dgvVentas.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvVentas.MultiSelect = false;
                dgvVentas.RowHeadersVisible = false;

                dgvVentas.BackgroundColor = Color.White;
                dgvVentas.GridColor = Color.LightGray;
                dgvVentas.BorderStyle = BorderStyle.FixedSingle;
                dgvVentas.RowTemplate.Height = 30;

                dgvVentas.Columns.Clear();

                //Columna identificador.
                DataGridViewTextBoxColumn columnaId =
                    new DataGridViewTextBoxColumn();

                columnaId.Name = "Id";
                columnaId.DataPropertyName = "Id";
                columnaId.Visible = false;

                dgvVentas.Columns.Add(columnaId);

                //Columna número de factura.
                DataGridViewTextBoxColumn columnaNumero =
                    new DataGridViewTextBoxColumn();

                columnaNumero.Name = "NumeroVenta";
                columnaNumero.DataPropertyName = "NumeroVenta";
                columnaNumero.HeaderText = "Número de factura";
                columnaNumero.FillWeight = 20;

                dgvVentas.Columns.Add(columnaNumero);

                //Columna cliente.
                DataGridViewTextBoxColumn columnaCliente =
                    new DataGridViewTextBoxColumn();

                columnaCliente.Name = "Cliente";
                columnaCliente.DataPropertyName = "Cliente";
                columnaCliente.HeaderText = "Cliente";
                columnaCliente.FillWeight = 25;

                dgvVentas.Columns.Add(columnaCliente);

                //Columna fecha.
                DataGridViewTextBoxColumn columnaFecha =
                    new DataGridViewTextBoxColumn();

                columnaFecha.Name = "FechaVenta";
                columnaFecha.DataPropertyName = "FechaVenta";
                columnaFecha.HeaderText = "Fecha";
                columnaFecha.FillWeight = 15;
                columnaFecha.DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvVentas.Columns.Add(columnaFecha);

                //Columna subtotal.
                DataGridViewTextBoxColumn columnaSubtotal =
                    new DataGridViewTextBoxColumn();

                columnaSubtotal.Name = "Subtotal";
                columnaSubtotal.DataPropertyName = "Subtotal";
                columnaSubtotal.HeaderText = "Subtotal";
                columnaSubtotal.FillWeight = 15;
                columnaSubtotal.DefaultCellStyle.Format = "N2";
                columnaSubtotal.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvVentas.Columns.Add(columnaSubtotal);

                //Columna IVA.
                DataGridViewTextBoxColumn columnaIVA =
                    new DataGridViewTextBoxColumn();

                columnaIVA.Name = "IVA";
                columnaIVA.DataPropertyName = "IVA";
                columnaIVA.HeaderText = "IVA";
                columnaIVA.FillWeight = 10;
                columnaIVA.DefaultCellStyle.Format = "N2";
                columnaIVA.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvVentas.Columns.Add(columnaIVA);

                //Columna total.
                DataGridViewTextBoxColumn columnaTotal =
                    new DataGridViewTextBoxColumn();

                columnaTotal.Name = "Total";
                columnaTotal.DataPropertyName = "Total";
                columnaTotal.HeaderText = "Total";
                columnaTotal.FillWeight = 15;
                columnaTotal.DefaultCellStyle.Format = "N2";
                columnaTotal.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvVentas.Columns.Add(columnaTotal);

                //Columna estado.
                DataGridViewCheckBoxColumn columnaEstado =
                    new DataGridViewCheckBoxColumn();

                columnaEstado.Name = "Activo";
                columnaEstado.DataPropertyName = "Activo";
                columnaEstado.HeaderText = "Activo";
                columnaEstado.FillWeight = 12;
                columnaEstado.ThreeState = false;
                columnaEstado.TrueValue = true;
                columnaEstado.FalseValue = false;
                columnaEstado.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                columnaEstado.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvVentas.Columns.Add(columnaEstado);

                //Configuracion general y formato final.
                Utilidades.ConfigurarDataGridView(dgvVentas, this);
                AplicarEstiloTablaVentas();

                dgvVentas.Left = (gbVentas.ClientSize.Width - dgvVentas.Width) / 2;
                dgvVentas.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al configurar la lista de ventas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para aplicar negrita unicamente a los encabezados.
        private void AplicarEstiloTablaVentas()
        {
            try
            {
                Font fuenteEncabezado =
                    new Font("Segoe UI", 9.5F, FontStyle.Bold);

                Font fuenteFilas =
                    new Font("Segoe UI", 9.5F, FontStyle.Regular);

                //Encabezados: negrita y texto negro.
                dgvVentas.EnableHeadersVisualStyles = false;
                dgvVentas.ColumnHeadersDefaultCellStyle.Font = fuenteEncabezado;
                dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

                //Estilo general de las filas: letra normal.
                dgvVentas.DefaultCellStyle.Font = fuenteFilas;
                dgvVentas.RowsDefaultCellStyle.Font = fuenteFilas;
                dgvVentas.AlternatingRowsDefaultCellStyle.Font = fuenteFilas;
                dgvVentas.RowTemplate.DefaultCellStyle.Font = fuenteFilas;

                //Texto negro en las filas.
                dgvVentas.DefaultCellStyle.ForeColor = Color.Black;
                dgvVentas.RowsDefaultCellStyle.ForeColor = Color.Black;
                dgvVentas.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

                //Mantener letra normal en cada columna.
                foreach (DataGridViewColumn columna in dgvVentas.Columns)
                {
                    columna.DefaultCellStyle.Font = fuenteFilas;
                    columna.DefaultCellStyle.ForeColor = Color.Black;
                    columna.DefaultCellStyle.SelectionForeColor = Color.Black;
                }

                //Seleccion con fondo verde suave y texto negro normal.
                Color colorSeleccion = Color.FromArgb(200, 230, 201);

                dgvVentas.DefaultCellStyle.SelectionBackColor = colorSeleccion;
                dgvVentas.RowsDefaultCellStyle.SelectionBackColor = colorSeleccion;
                dgvVentas.AlternatingRowsDefaultCellStyle.SelectionBackColor = colorSeleccion;

                dgvVentas.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgvVentas.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                dgvVentas.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al aplicar el formato de la lista de ventas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para buscar facturas.
        private void BuscarFacturas(string texto, bool mostrarInactivos)
        {
            try
            {
                //Limpiar la tabla antes de buscar.
                dgvVentas.DataSource = null;
                listaVentas.Clear();

                //Consultar las facturas segun el estado seleccionado.
                listaVentas = ventaServicio.BuscarVentas(
                    texto?.Trim() ?? string.Empty,
                    mostrarInactivos);

                //Preparar los datos para mostrar.
                var resultados = listaVentas.Select(v => new
                {
                    Id = v.Id,
                    NumeroVenta = v.NumeroVenta,
                    Cliente = v.Cliente.Nombre + " " + v.Cliente.Apellidos,
                    FechaVenta = v.FechaVenta,
                    Subtotal = v.Subtotal,
                    IVA = v.IVA,
                    Total = v.Total,
                    Activo = string.Equals(
                        v.Estado,
                        "Registrada",
                        StringComparison.OrdinalIgnoreCase)
                }).ToList();

                //Mostrar resultados en la tabla.
                dgvVentas.DataSource = resultados;

                //Reaplicar el formato despues de cargar los datos.
                AplicarEstiloTablaVentas();

                //Mostrar la tabla despues de la primera busqueda,
                // incluso cuando no existan registros.
                dgvVentas.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al buscar las facturas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para seleccionar una factura con doble clic y evitar usar facturas anuladas.
        private void dgvVentas_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                int ventaId = Convert.ToInt32(
                    dgvVentas.Rows[e.RowIndex].Cells["Id"].Value);

                //Buscar la factura seleccionada.
                Venta? venta = listaVentas
                    .FirstOrDefault(v => v.Id == ventaId);

                if (venta == null)
                    return;

                //Impedir seleccionar facturas anuladas.
                if (!string.Equals(
                    venta.Estado,
                    "Registrada",
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "La factura está anulada y no se puede utilizar.",
                        "Factura anulada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //Devolver la factura seleccionada.
                VentaSeleccionada = venta;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al seleccionar la factura: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Metodo para ajustar la lista.
        private void AjustarTablaVentas()
        {
            try
            {
                dgvVentas.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                dgvVentas.Left = 18;
                dgvVentas.Width = gbVentas.ClientSize.Width - 36;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al ajustar la lista de ventas: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
