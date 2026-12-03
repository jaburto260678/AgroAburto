
using System;
using MySql.Data.MySqlClient;
using AgroAburto.Entidades;
using System.Collections.Generic;

namespace AgroAburto.Datos.DAO
{
    public class ProveedorDAO
    {
        //Metodo para registrar un proveedor
        public void RegistrarProveedor(Proveedor proveedor)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                MySqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    //Registra los datos generales de la persona
                    string consultaPersona = @"INSERT INTO personas
                        (nombre, apellidos, telefono, correo,
                         direccion, fecha_ingreso, activo)
                        VALUES
                        (@nombre, @apellidos, @telefono, @correo,
                         @direccion, @fechaIngreso, @activo)";

                    MySqlCommand comandoPersona =
                        new MySqlCommand(consultaPersona, conexion, transaccion);

                    comandoPersona.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                    comandoPersona.Parameters.AddWithValue("@apellidos", proveedor.Apellidos);
                    comandoPersona.Parameters.AddWithValue("@telefono", proveedor.Telefono);

                    comandoPersona.Parameters.AddWithValue("@correo",
                        string.IsNullOrWhiteSpace(proveedor.Correo)
                        ? (object)DBNull.Value : proveedor.Correo);

                    comandoPersona.Parameters.AddWithValue("@direccion",
                        string.IsNullOrWhiteSpace(proveedor.Direccion)
                        ? (object)DBNull.Value : proveedor.Direccion);

                    comandoPersona.Parameters.AddWithValue("@fechaIngreso", proveedor.FechaIngreso);
                    comandoPersona.Parameters.AddWithValue("@activo", proveedor.Activo);

                    comandoPersona.ExecuteNonQuery();

                    //Obtiene el ID generado en personas
                    int personaId = Convert.ToInt32(comandoPersona.LastInsertedId);

                    //Registra los datos especificos del proveedor
                    string consultaProveedor = @"INSERT INTO proveedores
                        (persona_id, tipo_producto, cedula_juridica)
                        VALUES
                        (@personaId, @tipoProducto, @cedulaJuridica)";

                    MySqlCommand comandoProveedor =
                        new MySqlCommand(consultaProveedor, conexion, transaccion);

                    comandoProveedor.Parameters.AddWithValue("@personaId", personaId);
                    comandoProveedor.Parameters.AddWithValue("@tipoProducto", proveedor.TipoProducto);
                    comandoProveedor.Parameters.AddWithValue("@cedulaJuridica", proveedor.CedulaJuridica);

                    comandoProveedor.ExecuteNonQuery();

                    //Confirma ambas inserciones
                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    //Devuelve todo
                    transaccion.Rollback();
                    //Mensaje de error al registrar
                    throw new Exception(
                        "No se pudo registrar el proveedor: " + ex.Message);
                }
            }
        }

        //Metodo para listar proveedores
        public List<Proveedor> ListarProveedores()
        {
            List<Proveedor> listaProveedores = new List<Proveedor>();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"SELECT
                        p.id,
                        p.nombre,
                        p.apellidos,
                        p.telefono,
                        p.correo,
                        p.direccion,
                        p.fecha_ingreso,
                        p.activo,
                        pr.tipo_producto,
                        pr.cedula_juridica
                        FROM personas p
                        INNER JOIN proveedores pr ON p.id = pr.persona_id";

                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            while (lector.Read())
                            {
                                Proveedor proveedor = new Proveedor(
                                    lector.GetInt32("id"),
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
                                    lector.GetString("tipo_producto"),
                                    lector.GetString("cedula_juridica")
                                );

                                listaProveedores.Add(proveedor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Mensaje de error al listar
                throw new Exception(
                    "No se pudieron listar los proveedores: " + ex.Message);
            }
            //Devuelve la lista de proveedores
            return listaProveedores;
        }

        //Metodo para actualizar un proveedor
        public void ActualizarProveedor(Proveedor proveedor)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                MySqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    //Actualiza los datos personales
                    string consultaPersona = @"UPDATE personas SET
                        nombre = @nombre,
                        apellidos = @apellidos,
                        telefono = @telefono,
                        correo = @correo,
                        direccion = @direccion,
                        activo = @activo
                        WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(
                        consultaPersona, conexion, transaccion))
                    {
                        comando.Parameters.AddWithValue("@id", proveedor.Id);
                        comando.Parameters.AddWithValue("@nombre", proveedor.Nombre);
                        comando.Parameters.AddWithValue("@apellidos", proveedor.Apellidos);
                        comando.Parameters.AddWithValue("@telefono", proveedor.Telefono);

                        comando.Parameters.AddWithValue("@correo",
                            string.IsNullOrWhiteSpace(proveedor.Correo)
                            ? (object)DBNull.Value : proveedor.Correo);

                        comando.Parameters.AddWithValue("@direccion",
                            string.IsNullOrWhiteSpace(proveedor.Direccion)
                            ? (object)DBNull.Value : proveedor.Direccion);

                        comando.Parameters.AddWithValue("@activo", proveedor.Activo);

                        comando.ExecuteNonQuery();
                    }

                    //Actualiza los datos especificos del proveedor
                    string consultaProveedor = @"UPDATE proveedores SET
                        tipo_producto = @tipoProducto,
                        cedula_juridica = @cedulaJuridica
                        WHERE persona_id = @id";

                    using (MySqlCommand comando = new MySqlCommand(
                        consultaProveedor, conexion, transaccion))
                    {
                        comando.Parameters.AddWithValue("@id", proveedor.Id);
                        comando.Parameters.AddWithValue("@tipoProducto", proveedor.TipoProducto);
                        comando.Parameters.AddWithValue("@cedulaJuridica", proveedor.CedulaJuridica);

                        comando.ExecuteNonQuery();
                    }

                    //Confirma los cambios
                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    //Devuelve todo
                    transaccion.Rollback();
                    //Mensaje de error en la actualizacion
                    throw new Exception(
                        "No se pudo actualizar el proveedor: " + ex.Message);
                }
            }
        }

        //Metodo para desactivar un proveedor
        public void DesactivarProveedor(int id)
        {
            using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                try
                {
                    conexion.Open();

                    string consulta = @"UPDATE personas
                        SET activo = 0
                        WHERE id = @id";

                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", id);

                        comando.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    //Mensaje de error de desactivacion 
                    throw new Exception(
                        "No se pudo desactivar el proveedor: " + ex.Message);
                }
            }
        }
    }
}

