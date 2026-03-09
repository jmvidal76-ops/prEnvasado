using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.ParosPerdidas
{
    public class ParosPerdidasRelevoTurno_DTO
    {
        public string Maquina { get; set; }
        public bool PorDuracion { get; set; }
        public List<ParosPerdidasRTGrupo_DTO> Motivos { get; set; }

        public ParosPerdidasRelevoTurno_DTO()
        {
            Motivos = new List<ParosPerdidasRTGrupo_DTO>();
        }
    }

    public class ParosPerdidasRTGrupo_DTO
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public bool PorDuracion { get; set; }
        public List<ParosPerdidasRTGrupo_DTO> SubGrupo { get; set; }
        public List<ParosRT_DTO> Paros { get; set; }

        public ParosPerdidasRTGrupo_DTO()
        {
            SubGrupo = new List<ParosPerdidasRTGrupo_DTO>();
            Paros = new List<ParosRT_DTO>();
        }
    }

    public class ParosRT_DTO
    {
        public TipoEnumTipoParo TipoParo { get; set; }
        public decimal Valor { get; set; }
        public string Comentario { get; set; }
        public bool PorDuracion { get; set; }
    }
}
