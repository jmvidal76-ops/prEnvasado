using MSM_EnvasadoAPI.Models.PropiedadesMMPP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.PropiedadesMMPP
{
    public class MapperPropiedadesMMPP
    {
        public static List<PropiedadesMMPP_DTO> MapearTablaListaDTOPropiedadesMMPP(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new PropiedadesMMPP_DTO
                {
                    IdPropiedad = row.Table.Columns.Contains("IdPropiedad") ? row.Field<int>("IdPropiedad") : 0,
                    CodigoEAN = row.Table.Columns.Contains("CodigoEAN") ? row.Field<string>("CodigoEAN") : string.Empty,
                    CodigoMaterial = row.Table.Columns.Contains("CodigoMaterial") ? row.Field<string>("CodigoMaterial") : string.Empty,
                    DescripcionMaterial = row.Table.Columns.Contains("DescripcionMaterial") ? row.Field<string>("DescripcionMaterial") : string.Empty,
                    DescripcionPropiedad = row.Table.Columns.Contains("DescripcionPropiedad") ? row.Field<string>("DescripcionPropiedad") : string.Empty,
                    Valor = row.Table.Columns.Contains("Valor") ? row.Field<string>("Valor") : string.Empty,
                    UnidadMedida = row.Table.Columns.Contains("UnidadMedida") ? row.Field<string>("UnidadMedida") : string.Empty,
                    IdProveedor = row.Table.Columns.Contains("IdProveedor") ? row.Field<int>("IdProveedor") : 0,
                    DescripcionProveedor = row.Table.Columns.Contains("DescripcionProveedor") ? row.Field<string>("DescripcionProveedor") : string.Empty,
                }).ToList();
        }
    }
}
