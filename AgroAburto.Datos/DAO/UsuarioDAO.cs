
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using AgroAburto.Entidades;
using MySql.Data.MySqlClient;

namespace AgroAburto.Datos.DAO
{
    public class UsuarioDAO
    {
        //Generacion de hash seguro para la contraseña.
        private string GenerarHash(string clave)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                clave,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return $"PBKDF2${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }


        //Verificacion de la contraseña almacenada.
        private bool VerificarHash(string clave, string hashAlmacenado)
        {
            try
            {
                string[] partes = hashAlmacenado.Split('$');

                if (partes.Length != 3 || partes[0] != "PBKDF2")
                    return false;

                byte[] salt = Convert.FromBase64String(partes[1]);
                byte[] hashOriginal = Convert.FromBase64String(partes[2]);

                byte[] hashIngresado = Rfc2898DeriveBytes.Pbkdf2(
                    clave,
                    salt,
                    100000,
                    HashAlgorithmName.SHA256,
                    hashOriginal.Length
                );

                return CryptographicOperations.FixedTimeEquals(
                    hashOriginal,
                    hashIngresado
                );
            }
            catch (FormatException)
            {
                return false;
            }
            catch (Exception ex)
            {
                //Mensaje de error al verificar contraseña.
                throw new Exception(
                    "Error al verificar la contraseña: " + ex.Message, ex);
            }
        }

        //Autenticacion de usuario.
        public Usuario? AutenticarUsuario(string nombreUsuario, string clave)
        {
            try
            {
                using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                {
                    conn.Open();

                    string query = @"
                SELECT
                    p.id,
                    p.nombre,
                    p.apellidos,
                    p.telefono,
                    p.correo,
                    p.direccion,
                    p.fecha_ingreso,
                    p.activo,
                    u.nombre_usuario,
                    u.clave,
                    u.rol
                FROM personas p
                INNER JOIN usuarios u
                    ON p.id = u.persona_id
                WHERE u.nombre_usuario = @nombre_usuario
                  AND p.activo = 1
                LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@nombre_usuario", nombreUsuario);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return null;

                            string hashAlmacenado =
                                reader["clave"].ToString()!;

                            if (!VerificarHash(clave, hashAlmacenado))
                                return null;

                            return new Usuario(
                                Convert.ToInt32(reader["id"]),
                                reader["nombre"].ToString()!,
                                reader["apellidos"].ToString()!,
                                reader["telefono"].ToString()!,
                                reader["correo"] == DBNull.Value
                                    ? "" : reader["correo"].ToString()!,
                                reader["direccion"] == DBNull.Value
                                    ? "" : reader["direccion"].ToString()!,
                                Convert.ToDateTime(reader["fecha_ingreso"]),
                                Convert.ToBoolean(reader["activo"]),
                                reader["rol"].ToString()!,
                                reader["nombre_usuario"].ToString()!,
                                "" // No devolvemos el hash de la contraseña.
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Mensaje si la autentificacion falla
                throw new Exception(
                    "Error al autenticar el usuario: " + ex.Message, ex);
            }
        }

        //Registrar un usuario.
        public void RegistrarUsuario(Usuario usuario)
        {
            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        //Insertar datos personales.
                        string queryPersona = @"
                            INSERT INTO personas
                            (nombre, apellidos, telefono, correo,
                             direccion, fecha_ingreso, activo)
                            VALUES
                            (@nombre, @apellidos, @telefono, @correo,
                             @direccion, @fecha_ingreso, @activo)";

                        using (MySqlCommand cmd = new MySqlCommand(
                            queryPersona, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@nombre", usuario.Nombre);

                            cmd.Parameters.AddWithValue(
                                "@apellidos", usuario.Apellidos);

                            cmd.Parameters.AddWithValue(
                                "@telefono", usuario.Telefono);

                            cmd.Parameters.AddWithValue(
                                "@correo",
                                string.IsNullOrWhiteSpace(usuario.Correo)
                                ? DBNull.Value : usuario.Correo);

                            cmd.Parameters.AddWithValue(
                                "@direccion",
                                string.IsNullOrWhiteSpace(usuario.Direccion)
                                ? DBNull.Value : usuario.Direccion);

                            cmd.Parameters.AddWithValue(
                                "@fecha_ingreso", usuario.FechaIngreso);

                            cmd.Parameters.AddWithValue(
                                "@activo", usuario.Activo);

                            cmd.ExecuteNonQuery();

                            usuario.Id = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        //Insertar datos del usuario.
                        string queryUsuario = @"
                            INSERT INTO usuarios
                            (persona_id, nombre_usuario, clave, rol)
                            VALUES
                            (@persona_id, @nombre_usuario, @clave, @rol)";

                        using (MySqlCommand cmd = new MySqlCommand(
                            queryUsuario, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@persona_id", usuario.Id);

                            cmd.Parameters.AddWithValue(
                                "@nombre_usuario", usuario.NombreUsuario);

                            cmd.Parameters.AddWithValue(
                                "@clave", GenerarHash(usuario.Clave));

                            cmd.Parameters.AddWithValue(
                                "@rol", usuario.Rol);

                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        //Devuelve todo
                        trans.Rollback();
                        //Mensaje de error al registrar
                        throw new Exception(
                            "Error al registrar el usuario: " + ex.Message, ex);
                    }
                }
            }
        }

        //Listar los usuarios.
        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            try
            {
                using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                {
                    conn.Open();

                    string query = @"
                SELECT
                    p.id,
                    p.nombre,
                    p.apellidos,
                    p.telefono,
                    p.correo,
                    p.direccion,
                    p.fecha_ingreso,
                    p.activo,
                    u.nombre_usuario,
                    u.clave,
                    u.rol
                FROM personas p
                INNER JOIN usuarios u
                    ON p.id = u.persona_id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Usuario usuario = new Usuario(
                                Convert.ToInt32(reader["id"]),
                                reader["nombre"].ToString()!,
                                reader["apellidos"].ToString()!,
                                reader["telefono"].ToString()!,
                                reader["correo"] == DBNull.Value
                                    ? "" : reader["correo"].ToString()!,
                                reader["direccion"] == DBNull.Value
                                    ? "" : reader["direccion"].ToString()!,
                                Convert.ToDateTime(reader["fecha_ingreso"]),
                                Convert.ToBoolean(reader["activo"]),
                                reader["rol"].ToString()!,
                                reader["nombre_usuario"].ToString()!,
                                reader["clave"].ToString()!
                            );

                            lista.Add(usuario);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(
                    "Error al consultar los usuarios: " + ex.Message, ex);
            }

            return lista;
        }

        //Actualizacion de usuario.
        public void ActualizarUsuario(Usuario usuario)
        {
            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                using (MySqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        //Actualizacion datos personales.
                        string queryPersona = @"
                            UPDATE personas
                            SET nombre = @nombre,
                                apellidos = @apellidos,
                                telefono = @telefono,
                                correo = @correo,
                                direccion = @direccion
                            WHERE id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(
                            queryPersona, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@nombre", usuario.Nombre);

                            cmd.Parameters.AddWithValue(
                                "@apellidos", usuario.Apellidos);

                            cmd.Parameters.AddWithValue(
                                "@telefono", usuario.Telefono);

                            cmd.Parameters.AddWithValue(
                                "@correo",
                                string.IsNullOrWhiteSpace(usuario.Correo)
                                ? DBNull.Value : usuario.Correo);

                            cmd.Parameters.AddWithValue(
                                "@direccion",
                                string.IsNullOrWhiteSpace(usuario.Direccion)
                                ? DBNull.Value : usuario.Direccion);

                            cmd.Parameters.AddWithValue(
                                "@id", usuario.Id);

                            cmd.ExecuteNonQuery();
                        }

                        //Actualizacion datos de acceso.
                        string queryUsuario;

                        if (!string.IsNullOrWhiteSpace(usuario.Clave))
                        {
                            queryUsuario = @"
                                UPDATE usuarios
                                SET nombre_usuario = @nombre_usuario,
                                    clave = @clave,
                                    rol = @rol
                                WHERE persona_id = @id";
                        }
                        else
                        {
                            queryUsuario = @"
                                UPDATE usuarios
                                SET nombre_usuario = @nombre_usuario,
                                    rol = @rol
                                WHERE persona_id = @id";
                        }

                        using (MySqlCommand cmd = new MySqlCommand(
                            queryUsuario, conn, trans))
                        {
                            cmd.Parameters.AddWithValue(
                                "@nombre_usuario", usuario.NombreUsuario);

                            cmd.Parameters.AddWithValue(
                                "@rol", usuario.Rol);

                            cmd.Parameters.AddWithValue(
                                "@id", usuario.Id);

                            if (!string.IsNullOrWhiteSpace(usuario.Clave))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@clave", GenerarHash(usuario.Clave));
                            }

                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        //Devuelve todo
                        trans.Rollback();
                        //Mensaje de error al actualizar
                        throw new Exception(
                            "Error al actualizar el usuario: " + ex.Message, ex);
                    }
                }
            }
        }

        //Desactivacion logica usuario.
        public void DesactivarUsuario(int id)
        {
            try
            {
                using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                {
                    conn.Open();

                    string query = @"
                        UPDATE personas
                        SET activo = 0
                        WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            throw new Exception(
                                "No se encontró el usuario indicado.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Mensaje al desactivar usuario
                throw new Exception(
                    "Error al desactivar el usuario: " + ex.Message, ex);
            }
        }
    }
}

