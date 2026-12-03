
using System;
using System.Collections.Generic;
using System.Linq;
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
            dgvProveedores.CellClick += dgvProveedores_CellClick;

            //Configuracion busqueda.
            Utilidades.ConfigurarBusqueda(
                btnBuscar,
                txtBuscar,
                this,
                checkBox: chkEstado,
                buscar: (texto, mostrarInactivos) =>
                    BuscarProveedores(texto, mostrarInactivos)
            );

            //Configuracion del DataGridView.
            Utilidades.ConfigurarDataGridView(dgvProveedores, this);

            //Aplicar centrado del DataGridView.
            this.Resize += (s, e) =>
            {
                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
            };

            //Centrar título.
            pnlEncabezado.Resize += (s, e) =>
                Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            Utilidades.CentrarTitulo(lblTitulo, pnlEncabezado);

            //Centrar GroupBox.
            this.Resize += (s, e) =>
            {
                Utilidades.CentrarGroupBox(gbProveedor, this);
            };

            //Configuracion botones.
            this.Resize += (s, e) =>
            {
                Utilidades.ConfigurarBotones(this,
                    btnGuardar,
                    btnModificar,
                    btnEliminar,
                    btnLimpiar,
                    btnVolver);
            };

            //Configuracion GroupBox al iniciar.
            Utilidades.CentrarGroupBox(gbProveedor, this);

            //Configuracion botones al iniciar.
            Utilidades.ConfigurarBotones(this,
                btnGuardar,
                btnModificar,
                btnEliminar,
                btnLimpiar,
                btnVolver);

            //Categorias de productos.
            cmbTipoProducto.Items.AddRange(new object[]
            {
                "Fruta",
                "Hortaliza",
                "Tuberculo",
                "Grano"
            });

            cmbTipoProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoProducto.SelectedIndex = -1;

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
                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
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

        //Metodo para buscar proveedores.
        private void BuscarProveedores(string texto, bool mostrarInactivos = false)
        {
            try
            {
                var proveedores = proveedorServicio.ListarProveedores();

                var filtrados = proveedores
                    .Where(p => mostrarInactivos ? !p.Activo : true)
                    .Where(p =>
                        string.IsNullOrWhiteSpace(texto) ||
                        (p.Nombre ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.Apellidos ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.Telefono ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.TipoProducto ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                        (p.CedulaJuridica ?? "").Contains(texto, StringComparison.OrdinalIgnoreCase) ||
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
                Utilidades.ConfigurarDataGridView(dgvProveedores, this);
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

            //Validar campos.
            if (!ValidarCampos())
                return;

            try
            {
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
