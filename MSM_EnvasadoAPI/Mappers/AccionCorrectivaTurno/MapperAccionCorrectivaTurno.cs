using MSM_EnvasadoAPI.Models.AccionCorrectivaTurno;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.AccionCorrectivaTurno
{
    public class MapperAccionCorrectivaTurno
    {
        public static List<AccionCorrectivaTurno_DTO> MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new AccionCorrectivaTurno_DTO
                {
                    Id = row.Table.Columns.Contains("AccionCorrectivaID") ? row.Field<int>("AccionCorrectivaID") : 0,
                    TurnoId = row.Table.Columns.Contains("TurnoID") ? row.Field<int>("TurnoID") : 0,
                    TurnoFecha = row.Table.Columns.Contains("TurnoFecha") ? row.Field<DateTime?>("TurnoFecha").KindUTC() : null,
                    IdTipoTurno = row.Table.Columns.Contains("IdTipoTurno") ? row.Field<int>("IdTipoTurno") : 0,
                    MaquinaId = row.Table.Columns.Contains("MaquinaID") ? row.Field<string>("MaquinaID") : string.Empty,
                    MaquinaNombre = row.Table.Columns.Contains("MaquinaNombre") ? row.Field<string>("MaquinaNombre") : string.Empty,
                    ParoId = row.Table.Columns.Contains("ParoID") ? row.Field<int?>("ParoID") : null,
                    ComentarioParo = row.Table.Columns.Contains("ComentarioParo") ? row.Field<string>("ComentarioParo") : string.Empty,
                    Duracion = row.Table.Columns.Contains("Duracion") ? row.Field<decimal>("Duracion") : 0,
                    PerdidaRendimiento = row.Table.Columns.Contains("PerdidaRendimiento") ? row.Field<decimal>("PerdidaRendimiento") : 0,
                    Responsable = row.Table.Columns.Contains("Responsable") ? row.Field<string>("Responsable") : string.Empty,
                    AccionRealizada = row.Table.Columns.Contains("AccionRealizada") ? row.Field<string>("AccionRealizada") : string.Empty,
                    Estado = row.Table.Columns.Contains("Estado") ? row.Field<bool>("Estado") : false,
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                    Observaciones = row.Table.Columns.Contains("Observaciones") ? row.Field<string>("Observaciones") : string.Empty,
                    OT = row.Table.Columns.Contains("OT") ? row.Field<int?>("OT") : null,
                    CreadaManual = row.Table.Columns.Contains("CreadaManual") ? row.Field<bool>("CreadaManual") : false,
                    ComentarioTurno = row.Table.Columns.Contains("ComentarioTurno") ? row.Field<string>("ComentarioTurno") : string.Empty,
                }).ToList();
        }

        public static List<AccionCorrectivaEmail_DTO> MapearTablaListaEmailsDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new AccionCorrectivaEmail_DTO
                {
                    Id = row.Table.Columns.Contains("IdEmailAccionCorrectiva") ? row.Field<int>("IdEmailAccionCorrectiva") : 0,
                    Email = row.Table.Columns.Contains("Email") ? row.Field<string>("Email") : string.Empty,
                    Nombre = row.Table.Columns.Contains("Nombre") && !row.IsNull("Nombre") ? row.Field<string>("Nombre") : null
                }).ToList();
        }
    }
}

