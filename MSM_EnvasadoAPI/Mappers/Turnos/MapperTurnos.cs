using MSM_EnvasadoAPI.Models.Turnos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.Turnos
{
    public class MapperTurnos
    {
        public static List<TurnosConBreak_DTO> MapearTablaListaTurnosConBreakDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new TurnosConBreak_DTO
                {
                    Id = row.Table.Columns.Contains("Id") ? row.Field<int>("Id") : 0,
                    IdLinea = row.Table.Columns.Contains("Linea") ? row.Field<string>("Linea") : string.Empty,
                    Fecha = row.Table.Columns.Contains("Fecha") ? row.Field<DateTime>("Fecha").Date.AddHours(12).KindUTC() : DateTime.UtcNow,
                    FechaInicio = row.Table.Columns.Contains("InicioTurno") ? row.Field<DateTime>("InicioTurno").KindUTC() : DateTime.UtcNow,
                    FechaFin = row.Table.Columns.Contains("FinTurno") ? row.Field<DateTime>("FinTurno").KindUTC() : DateTime.UtcNow,
                    FechaInicioBreak = row.Table.Columns.Contains("InicioBreak") ? row.Field<DateTime?>("InicioBreak").KindUTC() : null,
                    FechaFinBreak = row.Table.Columns.Contains("FinBreak") ? row.Field<DateTime?>("FinBreak").KindUTC() : null,
                    IdTipoTurno = row.Table.Columns.Contains("IdTipoTurno") ? row.Field<int>("IdTipoTurno") : 0,
                    TipoTurno = row.Table.Columns.Contains("NombreTurno") ? row.Field<string>("NombreTurno") : string.Empty
                })
                .ToList();
        }
    }
}
