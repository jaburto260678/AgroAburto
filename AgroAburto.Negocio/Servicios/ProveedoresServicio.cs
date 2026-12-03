
using System.Collections.Generic;
using AgroAburto.Datos.DAO;
using AgroAburto.Entidades;

namespace AgroAburto.Negocio.Servicios
{
    public class ProveedorServicio
    {
        //Instancia del DAO de proveedores
        private ProveedorDAO proveedorDAO = new ProveedorDAO();

        //Metodo para registrar proveedor
        public void RegistrarProveedor(Proveedor proveedor)
        {
            proveedorDAO.RegistrarProveedor(proveedor);
        }

        //Metodo para listar proveedores
        public List<Proveedor> ListarProveedores()
        {
            return proveedorDAO.ListarProveedores();
        }

        //Metodo para actualizar proveedor
        public void ActualizarProveedor(Proveedor proveedor)
        {
            proveedorDAO.ActualizarProveedor(proveedor);
        }

        //Metodo para desactivar proveedor
        public void DesactivarProveedor(int id)
        {
            proveedorDAO.DesactivarProveedor(id);
        }
    }
}
