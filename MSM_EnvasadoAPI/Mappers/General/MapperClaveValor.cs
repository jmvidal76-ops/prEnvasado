using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.General
{
    public class MapperClaveValor
    {
        public static List<ClaveValor_DTO> MapearTablaListaDTOClaveValor(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new ClaveValor_DTO
                {
                    Id = row.Table.Columns.Contains("Id") ? row.Field<int>("Id") : 0,
                    Valor = row.Table.Columns.Contains("Valor") ? row.Field<string>("Valor") : string.Empty,
                }).ToList();
        }

        public static List<Color_DTO> MapearTablaListaDTOExcelMarcaColor(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new Color_DTO
                {
                    Id = row.Table.Columns.Contains("IdExcelMarcaColor") ? row.Field<int>("IdExcelMarcaColor") : 0,
                    Descripcion = row.Table.Columns.Contains("Marca") ? row.Field<string>("Marca") : string.Empty,
                    Color = row.Table.Columns.Contains("Color") ? row.Field<string>("Color") : string.Empty,
                }).ToList();
        }
    }
}
