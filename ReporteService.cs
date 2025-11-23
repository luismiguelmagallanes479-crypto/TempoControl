using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;

namespace TempoControl
{
   
    
        public class ReporteService
        {
        // Servicio para generar reportes mensuales de horas trabajadas por empleado
        private readonly IEmpleadoRepository _empleadoRepo;
            private readonly IRegistroFichajeRepository _fichajeRepo;

        //  ESTE ES el Constructor que recibe los repositorios necesarios
        public ReporteService(IEmpleadoRepository empleadoRepo, IRegistroFichajeRepository fichajeRepo)
            {
                _empleadoRepo = empleadoRepo;
                _fichajeRepo = fichajeRepo;
            }

            public void GenerarReporteMensual(int mes, int año)
            {
                var empleados = _empleadoRepo.ObtenerTodos();

                Console.WriteLine("--- REPORTE MENSUAL ---");
                Console.WriteLine($"Mes: {mes}  Año: {año}");

            // Recorre cada empleado para calcular horas trabajadas
            foreach (var empleado in empleados)
                {
                    var fichajes = _fichajeRepo.ObtenerRegistrosPorEmpleado(empleado.ID, mes, año);

                    double totalHoras = 0;
                    int diasTrabajados = 0;

                    foreach (var f in fichajes)
                    {
                        if (f.HoraEntrada != null && f.HoraSalida != null)
                        {
                            diasTrabajados++;

                            totalHoras += (f.HoraSalida.Value - f.HoraEntrada.Value).TotalHours;
                        }
                    }

                    Console.WriteLine($"Empleado: {empleado.Nombre}");
                    Console.WriteLine($"Días trabajados por el empleado: {diasTrabajados}");
                    Console.WriteLine($"Horas trabajadas por el empleado: {totalHoras:F2}");
                }
            }
        }
}


