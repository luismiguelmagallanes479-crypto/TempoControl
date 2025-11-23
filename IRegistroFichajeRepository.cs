using System;
using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
    // aqui es donde se define la interfaz del repositorio de registros de fichaje
    public interface IRegistroFichajeRepository
    {
        void RegistrarEntrada(RegistroFichaje registro);
        void RegistrarSalida(int empleadoId, DateTime fechaHoraSalida);
        List<RegistroFichaje> ObtenerRegistrosPorEmpleado(int empleadoId, int mes, int año);
    }
}
