using MSM_EnvasadoAPI.Models.AccionCorrectivaTurno;
using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.AccionCorrectivaTurno
{
    public interface IAccionCorrectivaTurnoService
    {
        int CrearAccionesCorrectivasAuto(int idTurno, string creadoPor);
        int CrearAccionCorrectivaManual(AccionCorrectivaTurno_DTO accion);
        List<AccionCorrectivaTurno_DTO> ObtenerAccionCorrectivaTurno(int idTurno);
        List<AccionCorrectivaTurno_DTO> ObtenerAccionCorrectivaFiltro(string idLinea, DateTime inicio, DateTime fin);
        bool BorrarAccionCorrectivaTurno(int idTurno);
        bool BorrarAccionCorrectiva(int idAccionCorrectiva);
        bool EditarAccionCorrectivaTurno(AccionCorrectivaTurno_DTO datos, string actualizadoPor);
        bool PatchAccionCorrectivaTurno(List<MPatchOperation> datos, string actualizadoPor);
        bool EditarAccionCorrectivaTurnoPorParo(int idParo, string actualizadoPor);
        List<AccionCorrectivaEmail_DTO> ObtenerAccionCorrectivaEmails();
    }
}
