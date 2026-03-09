using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.General
{
    public class MapperGeneral
    {

        public static List<ParamsLinea_DTO> MapearTablaListaDTOParamsLinea(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new ParamsLinea_DTO
                {
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : String.Empty,
                    VelocidadNominal = row.Table.Columns.Contains("VelocidadNominal") ? row.Field<float>("VelocidadNominal") : 0,
                    OEE_Critico = row.Table.Columns.Contains("OEECritico") ? row.Field<float>("OEECritico") : 0,
                    OEE_Objetivo = row.Table.Columns.Contains("OEEObjetivo") ? row.Field<float>("OEEObjetivo") : 0,
                }).ToList();
        }
    }
}
