using MSM_EnvasadoAPI.Models.Turnos;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.Turnos
{
    public class MapperConsolidadoTurnos
    {
        public static List<ConsolidadoTurnos_DTO> MapearTablaListaDTO(DataTable dt, IGeneralService generalService)
        {
            return dt.AsEnumerable().Select(row =>
                new ConsolidadoTurnos_DTO
                {
                    IdConsolidadoTurno = row.Table.Columns.Contains("IdConsolidadoTurno") ? row.Field<long>("IdConsolidadoTurno") : 0,
                    IdTurno = row.Table.Columns.Contains("IdTurno") ? row.Field<int>("IdTurno") : 0,
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                    FechaTurno = row.Table.Columns.Contains("FechaTurno") ? row.Field<DateTime>("FechaTurno").Date.AddHours(12) : DateTime.MinValue,
                    InicioTurno = row.Table.Columns.Contains("InicioTurno") ? row.Field<DateTime>("InicioTurno") : DateTime.MinValue,
                    FinTurno = row.Table.Columns.Contains("FinTurno") ? row.Field<DateTime>("FinTurno") : DateTime.MinValue,
                    IdTipoTurno = row.Table.Columns.Contains("IdTipoTurno") ? row.Field<int>("IdTipoTurno") : 0,
                    OEECritico = row.Table.Columns.Contains("OEECritico") ? row.Field<float>("OEECritico") : 0,
                    OEEObjetivo = row.Table.Columns.Contains("OEEObjetivo") ? row.Field<float>("OEEObjetivo") : 0,
                    IC = row.Table.Columns.Contains("IC") ? row.Field<float>("IC") : 0,
                    Rendimiento = row.Table.Columns.Contains("Rendimiento") ? row.Field<float>("Rendimiento") : 0,
                    OEE = row.Table.Columns.Contains("OEE") ? row.Field<float>("OEE") : 0,
                    SemaforoColor = row.Table.Columns.Contains("SemaforoColor") ? row.Field<string>("SemaforoColor") : string.Empty,
                    ArranqueWO = row.Table.Columns.Contains("ArranqueWO") ? row.Field<bool>("ArranqueWO") : true,
                    ArranqueWOSemaforo = string.Empty,
                    FinalizacionWO = row.Table.Columns.Contains("FinalizacionWO") ? row.Field<bool>("FinalizacionWO") : true,
                    FinalizacionWOSemaforo = string.Empty,
                    GrupoIC = row.Table.Columns.Contains("GrupoIC") ? row.Field<int>("GrupoIC") : 0,
                    FechaModifRecalculoIC = row.Table.Columns.Contains("FechaModifRecalculoIC") ? row.Field<DateTime?>("FechaModifRecalculoIC") : null,
                    TiempoVaciadoTren = row.Table.Columns.Contains("TiempoVaciadoTren") ? row.Field<int>("TiempoVaciadoTren") : 0,
                    Comentario = row.Table.Columns.Contains("Comentario") ? row.Field<string>("Comentario") : string.Empty,
                    PaletsDespaletizadora = row.Table.Columns.Contains("PaletsDespaletizadora") ? row.Field<int>("PaletsDespaletizadora") : 0,
                    EnvasesLlenadora = row.Table.Columns.Contains("EnvasesLlenadora") ? row.Field<int>("EnvasesLlenadora") : 0,
                    CajasPacksEmpaquetadora = row.Table.Columns.Contains("CajasPacksEmpaquetadora") ? row.Field<int>("CajasPacksEmpaquetadora") : 0,
                    PaletsPaletizadora = row.Table.Columns.Contains("PaletsPaletizadora") ? row.Field<int>("PaletsPaletizadora") : 0,
                    EtiquetadoraPalets = row.Table.Columns.Contains("EtiquetadoraPalets") ? row.Field<int>("EtiquetadoraPalets") : 0,
                    RechazosVacios = row.Table.Columns.Contains("RechazosVacios") ? row.Field<int>("RechazosVacios") : 0,
                    RechazosLlenos = row.Table.Columns.Contains("RechazosLlenos") ? row.Field<int>("RechazosLlenos") : 0,
                    Cambios = row.Table.Columns.Contains("Cambios") ? row.Field<int>("Cambios") : 0,
                    Arranques = row.Table.Columns.Contains("Arranques") ? row.Field<int>("Arranques") : 0,
                })
                .Select(e =>
                {
                    e.ArranqueWOSemaforo = e.ArranqueWO ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.VERDE) : generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.ROJO);
                    e.FinalizacionWOSemaforo = e.FinalizacionWO ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.VERDE) : generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.ROJO);

                    return e;
                })
                .ToList();
        }
    }
}
