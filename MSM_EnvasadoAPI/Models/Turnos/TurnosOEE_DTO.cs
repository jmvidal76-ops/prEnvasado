using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Turnos
{
    public class TurnosOEE_DTO
    {
        public int Id { get; set; }
        public DateTime InicioTurno { get; set; }
        public DateTime FinTurno { get; set; }
        public DateTime? InicioBreak { get; set; }
        public DateTime? FinBreak { get; set; }
    }
}
