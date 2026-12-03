using AgroAburto.Datos.DAO;
using AgroAburto.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AgroAburto.Negocio.Servicios
{
    public class VentaServicio
    {
        //Instancia del DAO de ventas
        private VentaDAO ventaDAO = new VentaDAO();

        //Instancia del servicio de productos
        private ProductoServicio productoServicio = new ProductoServicio();

        //Instancia del servicio de clientes
        private ClienteServicio clienteServicio = new ClienteServicio();

        //Instancia del DAO de detalle de ventas.
        private readonly DetalleVentasDAO detalleVentasDAO =
            new DetalleVentasDAO();

        //Metodo para registrar una venta
        public void RegistrarVenta(Venta venta, List<DetalleVentas> detalles)
        {
            //Valida que exista un cliente seleccionado
            if (venta.Cliente == null)
                throw new Exception("Debe seleccionar un cliente.");

            //Verifica que el cliente exista y este activo
            Cliente? cliente = clienteServicio.ListarClientes()
                .FirstOrDefault(c => c.Id == venta.Cliente.Id && c.Activo);

            if (cliente == null)
                throw new Exception("El cliente no existe o está inactivo.");

            //Valida que existan productos en la venta
            if (detalles == null || detalles.Count == 0)
                throw new Exception("Debe agregar productos a la venta.");

            //Consulta los productos registrados
            List<Producto> productos = productoServicio.ListarProductos();

            //Inicializacion de variable de subtotal de la venta
            decimal subtotal = 0;

            //Recorre los detalles de la venta
            foreach (DetalleVentas detalle in detalles)
            {
                //Valida la cantidad del producto
                if (detalle.Cantidad <= 0 || detalle.Cantidad != Math.Round(detalle.Cantidad, 2))
                    throw new Exception("La cantidad debe ser mayor que cero y maximo dos decimales.");

                //Busca el producto seleccionado
                Producto? producto = productos.FirstOrDefault(
                    p => p.Id == detalle.Producto.Id && p.Activo);

                if (producto == null)
                    throw new Exception("El producto no existe o está inactivo.");

                //Verificacion de existencia disponible
                if (producto.Stock < detalle.Cantidad)
                    throw new Exception(
                        "No existe suficiente stock para el producto: " + producto.Nombre);

                //Asigna el producto registrado
                detalle.Producto = producto;

                //Obtiene el precio de venta del producto
                detalle.PrecioUnitario = producto.PrecioVenta;

                //Calcula subtotal del detalle
                detalle.Subtotal = Math.Round(detalle.Cantidad * detalle.PrecioUnitario, 2);

                //Suma el subtotal de cada producto
                subtotal += detalle.Subtotal;
            }

            //Calcula el IVA de la venta
            decimal iva = Math.Round(subtotal * 0.13m, 2);

            //Calcula el total de la venta con IVA 
            decimal total = subtotal + iva;

            //Asigna los datos calculados a la venta
            venta.Cliente = cliente;
            venta.FechaVenta = venta.FechaVenta.Date;
            venta.Subtotal = subtotal;
            venta.IVA = iva;
            venta.Total = total;
            venta.Estado = "Registrada";

            //Registrar la venta y sus detalles
            ventaDAO.RegistrarVenta(venta, detalles);
        }

        //Metodo para consultar el siguiente numero provisional de venta.
        public string ObtenerSiguienteNumeroVenta()
        {
            return ventaDAO.ObtenerSiguienteNumeroVenta();
        }

        //Metodo para buscar ventas por numero de factura o cliente.
        public List<Venta> BuscarVentas(string texto, bool mostrarInactivas)
        {
            //Permite consultar todas las facturas cuando el texto está vacío.
            texto = texto?.Trim() ?? string.Empty;

            return ventaDAO.BuscarVentas(texto, mostrarInactivas);
        }

        //Metodo para listar los detalles de una venta.
        public List<DetalleVentas> ListarDetallesPorVenta(int ventaId)
        {
            return detalleVentasDAO.ListarDetallesPorVenta(ventaId);
        }

        //Metodo para modificar una venta y sus detalles.
        public void ActualizarVenta(Venta venta, List<DetalleVentas> detalles)
        {
            //Valida que exista una factura seleccionada.
            if (venta.Id <= 0)
                throw new Exception("Debe seleccionar una factura.");

            //Valida que exista un cliente seleccionado.
            if (venta.Cliente == null)
                throw new Exception("Debe seleccionar un cliente.");

            //Verifica que el cliente exista y este activo.
            Cliente? cliente = clienteServicio.ListarClientes()
                .FirstOrDefault(c => c.Id == venta.Cliente.Id && c.Activo);

            if (cliente == null)
                throw new Exception("El cliente no existe o está inactivo.");

            //Valida que existan productos en la factura.
            if (detalles == null || detalles.Count == 0)
                throw new Exception("Debe agregar productos a la factura.");

            //Consulta los productos registrados.
            List<Producto> productos = productoServicio.ListarProductos();

            //Inicializacion de variable de subtotal de la venta.
            decimal subtotal = 0;

            //Recorre los detalles de la venta.
            foreach (DetalleVentas detalle in detalles)
            {
                //Valida la cantidad del producto.
                if (detalle.Cantidad <= 0 ||
                    detalle.Cantidad != Math.Round(detalle.Cantidad, 2))
                {
                    throw new Exception(
                        "La cantidad debe ser mayor que cero y máximo dos decimales.");
                }

                //Busca el producto seleccionado.
                Producto? producto = productos.FirstOrDefault(
                    p => p.Id == detalle.Producto.Id && p.Activo);

                if (producto == null)
                    throw new Exception(
                        "El producto no existe o está inactivo.");

                //Asigna el producto registrado.
                detalle.Producto = producto;

                //Calcula subtotal del detalle.
                detalle.Subtotal = Math.Round(
                    detalle.Cantidad * detalle.PrecioUnitario, 2);

                //Suma el subtotal de cada producto.
                subtotal += detalle.Subtotal;
            }

            //Calcula el IVA de la venta.
            decimal iva = Math.Round(subtotal * 0.13m, 2);

            //Calcula el total de la venta con IVA.
            decimal total = subtotal + iva;

            //Asigna los datos calculados a la venta.
            venta.Cliente = cliente;
            venta.Subtotal = subtotal;
            venta.IVA = iva;
            venta.Total = total;

            //Actualiza la venta y sus detalles.
            ventaDAO.ActualizarVenta(venta, detalles);
        }

        //Metodo para anular una venta y devolver las existencias al inventario.
        public void AnularVenta(int ventaId)
        {
            //Valida que exista una factura seleccionada.
            if (ventaId <= 0)
                throw new Exception("Debe seleccionar una factura válida.");

            //Anular la factura y devolver el inventario.
            ventaDAO.AnularVenta(ventaId);
        }
    }
}
