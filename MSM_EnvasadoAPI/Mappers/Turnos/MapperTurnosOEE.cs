using MSM_EnvasadoAPI.Models.Turnos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.Turnos
{
    public class MapperTurnosOEE
    {
        public static TurnosOEE_DTO MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new TurnosOEE_DTO
                {
                    Id = row.Table.Columns.Contains("Id") ? row.Field<int>("Id") : 0,
                    InicioTurno = row.Table.Columns.Contains("InicioTurno") ? row.Field<DateTime>("InicioTurno") : DateTime.MinValue,
                    FinTurno = row.Table.Columns.Contains("FinTurno") ? row.Field<DateTime>("FinTurno") : DateTime.MinValue,
                    InicioBreak = row.Table.Columns.Contains("InicioBreak") ? row.Field<DateTime?>("InicioBreak") : null,
                    FinBreak = row.Table.Columns.Contains("FinBreak") ? row.Field<DateTime?>("FinBreak") : null,
                }).ToList().FirstOrDefault();
        }
    }
}
