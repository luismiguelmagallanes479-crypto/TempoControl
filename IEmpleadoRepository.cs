// using System;
using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
    // aqui donde se define la interfaz del repositorio de empleados
    public interface IEmpleadoRepository
    {
        void Crear(Empleado empleado);
        Empleado ObtenerPorId(int id);
        List<Empleado> ObtenerTodos();   
        void Actualizar(Empleado empleado);
        void Desactivar(int id);
    }
}

