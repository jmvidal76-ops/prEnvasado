using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Turnos
{
    public class TurnosConBreak_DTO
    {
        public int Id { get; set; }
        public string IdLinea { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime? FechaInicioBreak { get; set; }
        public DateTime? FechaFinBreak { get; set; }
        public int IdTipoTurno { get; set; }
        public string TipoTurno { get; set; }
        public double Duracion { get
            {
                var tiempoTurno = FechaFin - FechaInicio;
                if (FechaInicioBreak != null && FechaFinBreak != null)
                {
                    tiempoTurno -= (DateTime)FechaFinBreak - (DateTime)FechaInicioBreak;
                }

                return tiempoTurno.TotalHours;
            } 
        }
    }
}
