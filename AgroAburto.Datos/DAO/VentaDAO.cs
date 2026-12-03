
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using AgroAburto.Entidades;
using AgroAburto.Datos;

namespace AgroAburto.Datos.DAO
{
    public class VentaDAO
    {
        //Instancia del DAO de detalle de ventas.
        private readonly DetalleVentasDAO detalleVentasDAO =
            new DetalleVentasDAO();

        //Metodo para registrar una venta
        public void RegistrarVenta(Venta venta, List<DetalleVentas> detalles)
        {
            //Validar que exista un cliente seleccionado
            if (venta.Cliente == null || venta.Cliente.Id <= 0)
                throw new Exception("Debe seleccionar un cliente válido.");

            //Validar que existan productos en la venta
            if (detalles == null || detalles.Count == 0)
                throw new Exception("La venta debe contener al menos un producto.");

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                MySqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    //Obtener y reservar el consecutivo dentro de la transacción.
                    string actualizarConsecutivo = @"
                        UPDATE consecutivos_venta
                        SET ultimo_numero = ultimo_numero + 1
                        WHERE id = 1";
                    using (MySqlCommand comandoConsecutivo = new MySqlCommand(actualizarConsecutivo, conexion, transaccion))
                    {
                        int filas = comandoConsecutivo.ExecuteNonQuery();
                        if (filas != 1)
                            throw new Exception("No se pudo actualizar el consecutivo de ventas.");
                    }

                    //Consultar el consecutivo definitivo.
                    string consultaConsecutivo = @"
                        SELECT ultimo_numero
                        FROM consecutivos_venta
                        WHERE id = 1";
                    long consecutivo;

                    using (MySqlCommand comandoConsecutivo =
                        new MySqlCommand(consultaConsecutivo, conexion, transaccion))
                    {
                        consecutivo = Convert.ToInt64(comandoConsecutivo.ExecuteScalar());
                    }

                    //Asignar el numero definitivo a la venta.
                    venta.NumeroVenta = "FAC-" + consecutivo.ToString("D6");
                    //Registrar los datos generales de la venta
                    string consultaVenta = @"INSERT INTO ventas
                        (numero_venta, fecha_venta, cliente_id,
                         subtotal, iva, total, estado)
                        VALUES
                        (@numeroVenta, @fechaVenta, @clienteId,
                         @subtotal, @iva, @total, @estado)";

                    MySqlCommand comandoVenta =
                        new MySqlCommand(consultaVenta, conexion, transaccion);

                    comandoVenta.Parameters.AddWithValue(
                        "@numeroVenta", venta.NumeroVenta);

                    comandoVenta.Parameters.AddWithValue(
                        "@fechaVenta", venta.FechaVenta);

                    comandoVenta.Parameters.AddWithValue(
                        "@clienteId", venta.Cliente.Id);

                    comandoVenta.Parameters.AddWithValue(
                        "@subtotal", venta.Subtotal);

                    comandoVenta.Parameters.AddWithValue(
                        "@iva", venta.IVA);

                    comandoVenta.Parameters.AddWithValue(
                        "@total", venta.Total);

                    comandoVenta.Parameters.AddWithValue(
                        "@estado", venta.Estado);

                    //Ejecutar el insert
                    comandoVenta.ExecuteNonQuery();

                    //Obtener el ID de la venta registrada
                    int ventaId = Convert.ToInt32(comandoVenta.LastInsertedId);

                    //Registrar los detalles de la venta
                    foreach (DetalleVentas detalle in detalles)
                    {
                        //Verifica que la cantidad sea valida
                        if (detalle.Cantidad <= 0 ||
                            detalle.Cantidad != Math.Round(detalle.Cantidad, 2))
                        {
                            throw new Exception(
                                "La cantidad debe ser mayor que cero y máximo dos decimales.");
                        }

                        //Verifica que exista un producto seleccionado
                        if (detalle.Producto == null || detalle.Producto.Id <= 0)
                            throw new Exception("El producto seleccionado no es válido.");

                        detalleVentasDAO.RegistrarDetalleVenta(
                            detalle, ventaId, conexion, transaccion);
                    }

                    //Confirmar todos los registros
                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    //Devuelve todas las transacciones.
                    transaccion.Rollback();

                    //Mensaje de error al registrar la venta
                    throw new Exception(
                        "No se pudo registrar la venta: " + ex.Message);
                }
            }
        }

        //Metodo para modificar una venta y sus detalles.
        public void ActualizarVenta(Venta venta, List<DetalleVentas> detalles)
        {
            //Validar que exista una venta seleccionada.
            if (venta.Id <= 0)
                throw new Exception("La factura seleccionada no es válida.");

            //Validar que exista un cliente seleccionado.
            if (venta.Cliente == null || venta.Cliente.Id <= 0)
                throw new Exception("Debe seleccionar un cliente válido.");

            //Validar que existan productos en la venta.
            if (detalles == null || detalles.Count == 0)
                throw new Exception("La factura debe contener al menos un producto.");

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        //Verificar que la factura exista y este registrada.
                        string consultaEstado = @"
                    SELECT estado
                    FROM ventas
                    WHERE id = @ventaId
                    FOR UPDATE";

                        string? estado;

                        using (MySqlCommand comando = new MySqlCommand(
                            consultaEstado, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", venta.Id);

                            object? resultado = comando.ExecuteScalar();

                            estado = resultado == null || resultado == DBNull.Value
                                ? null
                                : Convert.ToString(resultado);
                        }

                        if (estado == null)
                            throw new Exception("La factura no existe.");

                        if (estado != "Registrada")
                            throw new Exception(
                                "No se pueden modificar facturas anuladas.");

                        //Consultar los detalles originales de la factura.
                        string consultaDetalles = @"
                    SELECT producto_id, cantidad
                    FROM detalle_ventas
                    WHERE venta_id = @ventaId
                    FOR UPDATE";

                        List<(int ProductoId, decimal Cantidad)> detallesAnteriores =
                            new List<(int ProductoId, decimal Cantidad)>();

                        using (MySqlCommand comando = new MySqlCommand(
                            consultaDetalles, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", venta.Id);

                            using (MySqlDataReader lector = comando.ExecuteReader())
                            {
                                while (lector.Read())
                                {
                                    detallesAnteriores.Add((
                                        lector.GetInt32("producto_id"),
                                        lector.GetDecimal("cantidad")
                                    ));
                                }
                            }
                        }

                        //Devolver al inventario las cantidades originales.
                        foreach (var detalle in detallesAnteriores)
                        {
                            string devolverStock = @"
                        UPDATE productos
                        SET stock = stock + @cantidad
                        WHERE id = @productoId";

                            using (MySqlCommand comando = new MySqlCommand(
                                devolverStock, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@productoId", detalle.ProductoId);

                                if (comando.ExecuteNonQuery() != 1)
                                    throw new Exception(
                                        "No se pudo devolver el inventario del producto.");
                            }
                        }

                        //Actualizar los datos generales de la factura.
                        //El numero consecutivo y la fecha no se modifican.
                        string actualizarVenta = @"
                    UPDATE ventas SET
                        cliente_id = @clienteId,
                        subtotal = @subtotal,
                        iva = @iva,
                        total = @total
                    WHERE id = @ventaId
                    AND estado = 'Registrada'";

                        using (MySqlCommand comando = new MySqlCommand(
                            actualizarVenta, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", venta.Id);
                            comando.Parameters.AddWithValue("@clienteId", venta.Cliente.Id);
                            comando.Parameters.AddWithValue("@subtotal", venta.Subtotal);
                            comando.Parameters.AddWithValue("@iva", venta.IVA);
                            comando.Parameters.AddWithValue("@total", venta.Total);

                            if (comando.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "No se pudieron actualizar los datos de la factura.");
                        }

                        //Eliminar los detalles anteriores.
                        string eliminarDetalles = @"
                    DELETE FROM detalle_ventas
                    WHERE venta_id = @ventaId";

                        using (MySqlCommand comando = new MySqlCommand(
                            eliminarDetalles, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", venta.Id);
                            comando.ExecuteNonQuery();
                        }

                        //Registrar los nuevos detalles y descontar el inventario.
                        foreach (DetalleVentas detalle in detalles)
                        {
                            if (detalle.Cantidad <= 0 ||
                                detalle.Cantidad != Math.Round(detalle.Cantidad, 2))
                            {
                                throw new Exception(
                                    "La cantidad debe ser mayor que cero y máximo dos decimales.");
                            }

                            if (detalle.Producto == null || detalle.Producto.Id <= 0)
                                throw new Exception("El producto seleccionado no es válido.");

                            detalleVentasDAO.RegistrarDetalleVenta(
                                detalle, venta.Id, conexion, transaccion);
                        }

                        //Confirmar todos los cambios.
                        transaccion.Commit();
                    }
                    catch (Exception ex)
                    {
                        //Revertir todos los cambios.
                        try
                        {
                            transaccion.Rollback();
                        }
                        catch
                        {
                            //La transacción ya pudo haberse revertido.
                        }

                        throw new Exception(
                            "No se pudo actualizar la factura: " + ex.Message);
                    }
                }
            }
        }

        //Metodo para anular una venta y devolver las existencias al inventario.
        public void AnularVenta(int ventaId)
        {
            //Validar que exista una venta seleccionada.
            if (ventaId <= 0)
                throw new Exception("La factura seleccionada no es válida.");

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (MySqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        //Verificar que la factura exista y este registrada.
                        string consultaEstado = @"
                            SELECT estado
                            FROM ventas
                            WHERE id = @ventaId
                            FOR UPDATE";

                        string? estado;

                        using (MySqlCommand comando = new MySqlCommand(
                            consultaEstado, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", ventaId);

                            object? resultado = comando.ExecuteScalar();

                            estado = resultado == null || resultado == DBNull.Value
                                ? null
                                : Convert.ToString(resultado);
                        }

                        if (estado == null)
                            throw new Exception("La factura no existe.");

                        if (estado != "Registrada")
                            throw new Exception(
                                "La factura ya se encuentra anulada o no está registrada.");

                        //Consultar los detalles originales de la factura.
                        string consultaDetalles = @"
                            SELECT producto_id, cantidad
                            FROM detalle_ventas
                            WHERE venta_id = @ventaId
                            FOR UPDATE";

                        List<(int ProductoId, decimal Cantidad)> detalles =
                            new List<(int ProductoId, decimal Cantidad)>();

                        using (MySqlCommand comando = new MySqlCommand(
                            consultaDetalles, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", ventaId);

                            using (MySqlDataReader lector = comando.ExecuteReader())
                            {
                                while (lector.Read())
                                {
                                    detalles.Add((
                                        lector.GetInt32("producto_id"),
                                        lector.GetDecimal("cantidad")
                                    ));
                                }
                            }
                        }

                        //Devolver al inventario las cantidades registradas en la factura.
                        foreach (var detalle in detalles)
                        {
                            string devolverStock = @"
                                UPDATE productos
                                SET stock = stock + @cantidad
                                WHERE id = @productoId";

                            using (MySqlCommand comando = new MySqlCommand(
                                devolverStock, conexion, transaccion))
                            {
                                comando.Parameters.AddWithValue(
                                    "@cantidad", detalle.Cantidad);

                                comando.Parameters.AddWithValue(
                                    "@productoId", detalle.ProductoId);

                                if (comando.ExecuteNonQuery() != 1)
                                    throw new Exception(
                                        "No se pudo devolver el inventario de uno de los productos.");
                            }
                        }

                        //Cambiar el estado de la factura sin eliminar su historial.
                        string actualizarEstado = @"
                            UPDATE ventas
                            SET estado = 'Anulada'
                            WHERE id = @ventaId
                            AND estado = 'Registrada'";

                        using (MySqlCommand comando = new MySqlCommand(
                            actualizarEstado, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@ventaId", ventaId);

                            if (comando.ExecuteNonQuery() != 1)
                                throw new Exception(
                                    "No se pudo actualizar el estado de la factura.");
                        }

                        //Confirmar la anulacion y la devolucion del inventario.
                        transaccion.Commit();
                    }
                    catch (Exception ex)
                    {
                        //Revertir todos los cambios.
                        try
                        {
                            transaccion.Rollback();
                        }
                        catch
                        {
                            //La transacción ya pudo haberse revertido.
                        }

                        throw new Exception(
                            "No se pudo anular la factura: " + ex.Message);
                    }
                }
            }
        }

        //Metodo para listar las ventas registradas o anuladas
        public List<Venta> ListarVentas(bool mostrarInactivas)
        {
            List<Venta> listaVentas = new List<Venta>();

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                //Consultar las ventas y los datos del cliente
                string consulta = @"SELECT
                                        v.id,
                                        v.numero_venta,
                                        v.fecha_venta,
                                        v.subtotal,
                                        v.iva,
                                        v.total,
                                        v.estado,
                                        c.persona_id,
                                        c.nombre,
                                        c.apellidos,
                                        c.telefono,
                                        c.correo,
                                        c.direccion,
                                        c.fecha_ingreso,
                                        c.activo
                                    FROM ventas v
                                    INNER JOIN clientes c
                                        ON v.cliente_id = c.persona_id
                                    WHERE v.estado = @estado
                                    ORDER BY v.id DESC";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    //Filtrar ventas registradas o anuladas
                    comando.Parameters.AddWithValue(
                        "@estado",
                        mostrarInactivas ? "Anulada" : "Registrada");

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            //Crear cliente
                            Cliente cliente = new Cliente(
                                lector.GetInt32("persona_id"),
                                lector.GetString("nombre"),
                                lector.GetString("apellidos"),
                                lector.GetString("telefono"),
                                lector.GetString("correo"),
                                lector.GetString("direccion"),
                                lector.GetDateTime("fecha_ingreso"),
                                lector.GetBoolean("activo"),
                                lector.GetString("tipo"),
                                lector.GetString("cedula")
                            );

                            //Crear venta
                            Venta venta = new Venta(
                                lector.GetInt32("id"),
                                lector.GetString("numero_venta"),
                                lector.GetDateTime("fecha_venta"),
                                cliente,
                                lector.GetDecimal("subtotal"),
                                lector.GetDecimal("iva"),
                                lector.GetDecimal("total"),
                                lector.GetString("estado")
                            );

                            listaVentas.Add(venta);
                        }
                    }
                }
            }
            return listaVentas;
        }

        //Metodo para buscar ventas por numero de factura o cliente
        public List<Venta> BuscarVentas(string texto, bool mostrarInactivas)
        {
            List<Venta> listaVentas = new List<Venta>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    //Consultar las ventas por numero de factura o cliente
                    string consulta = @"SELECT
                                v.id,
                                v.numero_venta,
                                v.fecha_venta,
                                v.subtotal,
                                v.iva,
                                v.total,
                                v.estado,

                                p.id AS persona_id,
                                p.nombre,
                                p.apellidos,
                                p.telefono,
                                p.correo,
                                p.direccion,
                                p.fecha_ingreso,
                                p.activo,

                                c.tipo,
                                c.cedula

                            FROM ventas v

                            INNER JOIN clientes c
                                ON v.cliente_id = c.persona_id

                            INNER JOIN personas p
                                ON c.persona_id = p.id

                            WHERE (@mostrarAnuladas = 0 OR v.estado = 'Anulada')
                            AND (
                                v.numero_venta LIKE @texto
                                OR p.nombre LIKE @texto
                                OR p.apellidos LIKE @texto
                            )

                            ORDER BY v.id DESC";

                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        //Establecer los parametros de busqueda
                        //Si el check está activo, mostrar solo facturas anuladas.
                        //Si está desactivado, mostrar todas las facturas.
                        comando.Parameters.AddWithValue(
                            "@mostrarAnuladas",
                            mostrarInactivas ? 1 : 0);

                        comando.Parameters.AddWithValue(
                            "@texto", "%" + texto.Trim() + "%");

                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            while (lector.Read())
                            {
                                //Crear el objeto cliente
                                Cliente cliente = new Cliente(
                                    lector.GetInt32("persona_id"),
                                    lector.GetString("nombre"),
                                    lector.GetString("apellidos"),
                                    lector.GetString("telefono"),
                                    lector.IsDBNull(lector.GetOrdinal("correo"))
                                        ? ""
                                        : lector.GetString("correo"),
                                    lector.IsDBNull(lector.GetOrdinal("direccion"))
                                        ? ""
                                        : lector.GetString("direccion"),
                                    lector.GetDateTime("fecha_ingreso"),
                                    lector.GetBoolean("activo"),
                                    lector.GetString("tipo"),
                                    lector.GetString("cedula")
                                );

                                //Crear el objeto venta
                                Venta venta = new Venta(
                                    lector.GetInt32("id"),
                                    lector.GetString("numero_venta"),
                                    lector.GetDateTime("fecha_venta"),
                                    cliente,
                                    lector.GetDecimal("subtotal"),
                                    lector.GetDecimal("iva"),
                                    lector.GetDecimal("total"),
                                    lector.GetString("estado")
                                );

                                listaVentas.Add(venta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "No se pudieron buscar las ventas: " + ex.Message);
            }

            return listaVentas;
        }

        //Metodo para obtener una venta por su identificador
        public Venta? ObtenerVentaPorId(int ventaId)
        {
            Venta? venta = null;

            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                //Consultar los datos generales de la venta y su cliente
                string consulta = @"SELECT
                                v.id,
                                v.numero_venta,
                                v.fecha_venta,
                                v.subtotal,
                                v.iva,
                                v.total,
                                v.estado,
                                c.persona_id,
                                c.nombre,
                                c.apellidos,
                                c.telefono,
                                c.correo,
                                c.direccion,
                                c.fecha_ingreso,
                                c.activo,
                                c.tipo,
                                c.cedula
                            FROM ventas v
                            INNER JOIN clientes c
                                ON v.cliente_id = c.persona_id
                            WHERE v.id = @ventaId";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@ventaId", ventaId);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            //Crear el objeto cliente
                            Cliente cliente = new Cliente(
                                lector.GetInt32("persona_id"),
                                lector.GetString("nombre"),
                                lector.GetString("apellidos"),
                                lector.GetString("telefono"),
                                lector.GetString("correo"),
                                lector.GetString("direccion"),
                                lector.GetDateTime("fecha_ingreso"),
                                lector.GetBoolean("activo"),
                                lector.GetString("tipo"),
                                lector.GetString("cedula")
                            );

                            //Crear el objeto venta
                            venta = new Venta(
                                lector.GetInt32("id"),
                                lector.GetString("numero_venta"),
                                lector.GetDateTime("fecha_venta"),
                                cliente,
                                lector.GetDecimal("subtotal"),
                                lector.GetDecimal("iva"),
                                lector.GetDecimal("total"),
                                lector.GetString("estado")
                            );
                        }
                    }
                }
            }

            return venta;
        }

        //Metodo para obtener el siguiente numero provisional de venta.
        public string ObtenerSiguienteNumeroVenta()
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                string consulta = @"SELECT ultimo_numero + 1
                            FROM consecutivos_venta
                            WHERE id = 1";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    object? resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                        throw new Exception("No se encontró el consecutivo de ventas.");

                    long consecutivo = Convert.ToInt64(resultado);

                    return "FAC-" + consecutivo.ToString("D6");
                }
            }
        }

    }
}
