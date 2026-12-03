using AgroAburto.Entidades;
using AgroAburto.Negocio.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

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

            //Configurar el DataGridView.
            ConfigurarTablaVentas();

            //Ocultar la tabla al iniciar el formulario.
            dgvVentas.Visible = false;

            //Configuracion de busqueda.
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

            //Aplicar configuracion al cambiar el tamaño.
            this.Resize += (s, e) =>
            {
                Utilidades.ConfigurarDataGridView(dgvVentas, this);

                dgvVentas.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            };

            //Evento para seleccionar una factura.
            dgvVentas.CellDoubleClick += dgvVentas_CellDoubleClick;
        }

        //Metodo para configurar la tabla de ventas.
        private void ConfigurarTablaVentas()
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

            //Columna numero de factura.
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

            //Configuracion del DataGridView.
            Utilidades.ConfigurarDataGridView(dgvVentas, this);

            dgvVentas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        //Metodo para buscar facturas.
        private void BuscarFacturas(string texto, bool mostrarInactivos)
        {
            try
            {
                //Limpia la tabla antes de buscar.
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

                //Mostrar la tabla despues de la primera busqueda,
                //incluso cuando no existan registros.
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

        //Metodo para seleccionar una factura con doble clic.
        private void dgvVentas_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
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
                    "La factura está anulada y no se puede cargar. Seleccione una factura registrada.",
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
    }
}
