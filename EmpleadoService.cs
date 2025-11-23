using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempoControl
{
    // Aqui es para representar la clase EmpleadoService
    // que maneja la logica de negocio relacionada con los empleados
    public class EmpleadoService
    {
        private readonly IEmpleadoRepository empleadoRepository;
        public EmpleadoService(IEmpleadoRepository empleadoRepository)
        {
            this.empleadoRepository = empleadoRepository;
        }
        // este es el constructor de la clase EmpleadoService
        public void CrearEmpleado(string nombre, string apellido, string departamento, string posicion)
        {
            var empleado = new Empleado
            {
                Nombre = nombre,
                Apellido = apellido,
                Departamento = departamento,
                Posicion = posicion,
                Activo = true
            };
            empleadoRepository.Crear(empleado);
        }

        // este metodo obtiene un empleado por su ID
        public Empleado ObtenerEmpleadoPorId(int id)
        {
            return empleadoRepository.ObtenerPorId(id);
        }
        public List<Empleado> ObtenerTodosLosEmpleados()
        {
            return empleadoRepository.ObtenerTodos();
        }
        // este metodo actualiza la informacion de un empleado existente
        public void ActualizarEmpleado(int id, string nombre, string apellido, string departamento, string posicion)
        {
            var empleado = new Empleado
            {
                ID = id,
                Nombre = nombre,
                Apellido = apellido,
                Departamento = departamento,
                Posicion = posicion
            };
            empleadoRepository.Actualizar(empleado);
        }
        public void DesactivarEmpleado(int id)
        {
            empleadoRepository.Desactivar(id);
        }
    }
}
