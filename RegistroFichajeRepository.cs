using System;
using System.Collections.Generic;
using System.Linq;
 // using System.Text;
 // using System.Threading.Tasks;

namespace TempoControl
{
    // Implementación en memoria del repositorio de registros de fichaje
    public class RegistroFichajeRepository : IRegistroFichajeRepository
    {
        private readonly List<RegistroFichaje> registros = new List<RegistroFichaje>();
        private int nextId = 1;

        // aqui es donde se registran las entradas de los Fichajes
        public void RegistrarEntrada(RegistroFichaje registro)
        {
            registro.ID = nextId++;
            registros.Add(registro);
        }
        // aqui es donde se registran las salidas de los Fichajes
        public void RegistrarSalida(int empleadoId, DateTime fechaHoraSalida)
        {
            var registro = registros
                .Where(r => r.EmpleadoID == empleadoId && r.HoraSalida == null)
                .OrderByDescending(r => r.HoraEntrada)
                .FirstOrDefault();

            if (registro != null)
            {
                registro.HoraSalida = fechaHoraSalida;
            }
        }

        // aqui es donde se obtienen los registros de fichaje por empleado, mes y año
        public List<RegistroFichaje> ObtenerRegistrosPorEmpleado(int empleadoId, int mes, int año)
        {

            // ETAPA 6: Filtrar los registros por empleado, mes y año
            return registros
                .Where(r => r.EmpleadoID == empleadoId &&
                            r.HoraEntrada.HasValue &&
                            r.HoraEntrada.Value.Month == mes &&
                            r.HoraEntrada.Value.Year == año)
                .ToList();
        }
    }
}
