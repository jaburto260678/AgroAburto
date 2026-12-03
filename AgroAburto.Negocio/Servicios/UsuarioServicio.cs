
using System.Collections.Generic;
using AgroAburto.Datos.DAO;
using AgroAburto.Entidades;

namespace AgroAburto.Negocio.Servicios
{
    public class UsuarioServicio
    {
        //Instancia del DAO de usuarios
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        //Metodo para registrar usuario
        public void RegistrarUsuario(Usuario usuario)
        {
            usuarioDAO.RegistrarUsuario(usuario);
        }

        //Metodo para listar usuarios
        public List<Usuario> ListarUsuarios()
        {
            return usuarioDAO.ListarUsuarios();
        }

        //Metodo para actualizar usuario
        public void ActualizarUsuario(Usuario usuario)
        {
            usuarioDAO.ActualizarUsuario(usuario);
        }

        //Metodo para desactivar usuario
        public void DesactivarUsuario(int id)
        {
            usuarioDAO.DesactivarUsuario(id);
        }


        //Metodo para autenticar usuario.
        public Usuario? AutenticarUsuario(string nombreUsuario, string clave)
        {
            return usuarioDAO.AutenticarUsuario(nombreUsuario, clave);
        }

    }
}
