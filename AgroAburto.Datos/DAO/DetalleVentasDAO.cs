
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using AgroAburto.Entidades;

namespace AgroAburto.Datos.DAO
{
    public class DetalleVentasDAO
    {
        //Metodo para registrar un detalle de venta
        public void RegistrarDetalleVenta(
            DetalleVentas detalle,
            int ventaId,
            MySqlConnection conexion,
            MySqlTransaction transaccion)
        {
            try
            {
                //Validar la cantidad del producto
                if (detalle.Cantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor que cero.");

                //Verificar que exista un producto seleccionado
                if (detalle.Producto == null || detalle.Producto.Id <= 0)
                    throw new Exception("El producto seleccionado no es válido.");

                //Descontar la cantidad vendida del inventario
                string consultaStock = @"UPDATE productos
                    SET stock = stock - @cantidad
                    WHERE id = @productoId
                    AND activo = 1
                    AND stock >= @cantidad";

                using (MySqlCommand comando = new MySqlCommand(
                    consultaStock, conexion, transaccion))
                {
                    comando.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                    comando.Parameters.AddWithValue("@productoId", detalle.Producto.Id);

                    //Ejecutar descuento del inventario
                    int filasAfectadas = comando.ExecuteNonQuery();

                    if (filasAfectadas == 0)
                        throw new Exception(
                            "El producto no está disponible o no tiene suficiente existencia.");
                }

                //Registrar los datos del detalle de venta
                string consulta = @"INSERT INTO detalle_ventas
                    (venta_id, producto_id, cantidad, precio_unitario, subtotal)
                    VALUES
                    (@ventaId, @productoId, @cantidad, @precioUnitario, @subtotal)";

                using (MySqlCommand comando = new MySqlCommand(
                    consulta, conexion, transaccion))
                {
                    comando.Parameters.AddWithValue("@ventaId", ventaId);
                    comando.Parameters.AddWithValue("@productoId", detalle.Producto.Id);
                    comando.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                    comando.Parameters.AddWithValue("@precioUnitario", detalle.PrecioUnitario);
                    comando.Parameters.AddWithValue("@subtotal", detalle.Subtotal);

                    //Ejecutar el insert
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                //Mensaje de error al registrar el detalle
                throw new Exception(
                    "No se pudo registrar el detalle de la venta: " + ex.Message);
            }
        }

        //Metodo para listar los detalles de venta
        public List<DetalleVentas> ListarDetallesPorVenta(int ventaId)
        {
            List<DetalleVentas> lista = new List<DetalleVentas>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    //Consultar los detalles y las características de cada producto
                    string consulta = @"SELECT
                            dv.id AS detalle_id,
                            dv.venta_id,
                            dv.cantidad,
                            dv.precio_unitario,
                            dv.subtotal,

                            p.id AS producto_id,
                            p.codigo,
                            p.nombre,
                            p.descripcion,
                            p.precio_compra,
                            p.precio_venta,
                            p.stock,
                            p.fecha_ingreso,
                            p.fecha_vencimiento,
                            p.activo,

                            f.producto_id AS fruta_id,
                            f.tipo AS fruta_tipo,
                            f.madurez,
                            f.medida AS fruta_medida,

                            h.producto_id AS hortaliza_id,
                            h.tipo AS hortaliza_tipo,
                            h.medida AS hortaliza_medida,

                            t.producto_id AS tuberculo_id,
                            t.tipo AS tuberculo_tipo,
                            t.medida AS tuberculo_medida,

                            g.producto_id AS grano_id,
                            g.tipo AS grano_tipo,
                            g.medida AS grano_medida

                        FROM detalle_ventas dv

                        INNER JOIN productos p
                            ON dv.producto_id = p.id

                        LEFT JOIN frutas f
                            ON p.id = f.producto_id

                        LEFT JOIN hortalizas h
                            ON p.id = h.producto_id

                        LEFT JOIN tuberculos t
                            ON p.id = t.producto_id

                        LEFT JOIN granos g
                            ON p.id = g.producto_id

                        WHERE dv.venta_id = @ventaId

                        ORDER BY dv.id";

                    using (MySqlCommand comando = new MySqlCommand(
                        consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@ventaId", ventaId);

                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            while (lector.Read())
                            {
                                //Recuperar los datos generales del producto
                                int productoId = Convert.ToInt32(lector["producto_id"]);

                                string codigo = lector["codigo"].ToString()!;
                                string nombre = lector["nombre"].ToString()!;
                                string descripcion = lector["descripcion"] == DBNull.Value
                                    ? ""
                                    : lector["descripcion"].ToString()!;

                                decimal precioCompra = Convert.ToDecimal(lector["precio_compra"]);
                                decimal precioVenta = Convert.ToDecimal(lector["precio_venta"]);
                                decimal stock = Convert.ToDecimal(lector["stock"]);

                                DateTime fechaIngreso = Convert.ToDateTime(
                                    lector["fecha_ingreso"]);

                                DateTime? fechaVencimiento =
                                    lector["fecha_vencimiento"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(lector["fecha_vencimiento"]);

                                bool activo = Convert.ToBoolean(lector["activo"]);

                                Producto producto;

                                //Identificar si el producto es una fruta
                                if (lector["fruta_id"] != DBNull.Value)
                                {
                                    producto = new Fruta(
                                        productoId,
                                        codigo,
                                        nombre,
                                        descripcion,
                                        precioCompra,
                                        precioVenta,
                                        stock,
                                        fechaIngreso,
                                        fechaVencimiento,
                                        activo,
                                        lector["fruta_tipo"].ToString()!,
                                        lector["madurez"].ToString()!,
                                        lector["fruta_medida"].ToString()!
                                    );
                                }
                                //Identificar si el producto es una hortaliza
                                else if (lector["hortaliza_id"] != DBNull.Value)
                                {
                                    producto = new Hortaliza(
                                        productoId,
                                        codigo,
                                        nombre,
                                        descripcion,
                                        precioCompra,
                                        precioVenta,
                                        stock,
                                        fechaIngreso,
                                        fechaVencimiento,
                                        activo,
                                        lector["hortaliza_tipo"].ToString()!,
                                        lector["hortaliza_medida"].ToString()!
                                    );
                                }
                                //Identificar si el producto es un tuberculo
                                else if (lector["tuberculo_id"] != DBNull.Value)
                                {
                                    producto = new Tuberculo(
                                        productoId,
                                        codigo,
                                        nombre,
                                        descripcion,
                                        precioCompra,
                                        precioVenta,
                                        stock,
                                        fechaIngreso,
                                        fechaVencimiento,
                                        activo,
                                        lector["tuberculo_tipo"].ToString()!,
                                        lector["tuberculo_medida"].ToString()!
                                    );
                                }
                                //Identificar si el producto es un grano
                                else if (lector["grano_id"] != DBNull.Value)
                                {
                                    producto = new Grano(
                                        productoId,
                                        codigo,
                                        nombre,
                                        descripcion,
                                        precioCompra,
                                        precioVenta,
                                        stock,
                                        fechaIngreso,
                                        fechaVencimiento,
                                        activo,
                                        lector["grano_tipo"].ToString()!,
                                        lector["grano_medida"].ToString()!
                                    );
                                }
                                else
                                {
                                    throw new Exception(
                                        "No se encontró la categoría del producto: " + nombre);
                                }

                                //Crear el detalle de venta
                                DetalleVentas detalle = new DetalleVentas(
                                    Convert.ToInt32(lector["detalle_id"]),
                                    Convert.ToInt32(lector["venta_id"]),
                                    producto,
                                    Convert.ToDecimal(lector["cantidad"]),
                                    Convert.ToDecimal(lector["precio_unitario"]),
                                    Convert.ToDecimal(lector["subtotal"])
                                );

                                lista.Add(detalle);
                            }
                        }
                    }
                }

                return lista;
            }
            catch (Exception ex)
            {
                //Mensaje de error al listar los detalles de la venta
                throw new Exception(
                    "No se pudieron listar los detalles de la venta: " + ex.Message);
            }
        }
    }
}
