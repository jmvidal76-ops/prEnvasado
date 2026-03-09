using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.General
{
    public class MapperSemaforoColor
    {
        public static List<SemaforoColor_DTO> MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new SemaforoColor_DTO
                {
                    Id = row.Table.Columns.Contains("IdSemaforoColor") ? row.Field<int>("IdSemaforoColor") : 0,
                    Color = row.Table.Columns.Contains("Color") ? row.Field<string>("Color") : string.Empty,
                    Descripcion = row.Table.Columns.Contains("DescColor") ? row.Field<string>("DescColor") : string.Empty,
                }).ToList();
        }
    }
}
