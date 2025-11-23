// using System;
using System.Collections.Generic;
using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
    // Implementación en memoria del repositorio de empleados
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly List<Empleado> empleados = new List<Empleado>();

        private int nextId = 1;

        public void Crear(Empleado empleado)
        {
            empleado.ID = nextId++;
            empleados.Add(empleado);
        }
        public Empleado ObtenerPorId(int id)
        {
            return empleados.FirstOrDefault(e => e.ID == id && e.Activo);
        }
        public List<Empleado> ObtenerTodos()
        {
            return empleados.Where(e => e.Activo).ToList();
        }
        public void Actualizar(Empleado empleado)
        {
            var existente = ObtenerPorId(empleado.ID);
            if (existente != null)
            {
                existente.Nombre = empleado.Nombre;
                existente.Apellido = empleado.Apellido;
                existente.Departamento = empleado.Departamento;
                existente.Posicion = empleado.Posicion;
            }
        }
        public void Desactivar(int id)
        {
            var empleado = ObtenerPorId(id);
            if (empleado != null)
            {
                empleado.Activo = false;
            }
        }
    }
}
