using MSM_EnvasadoAPI.Models.Productos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Productos
{
    public class MapperProductos
    {
        public static List<RelacionProductos_DTO> MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new RelacionProductos_DTO
                {
                    Id = row.Table.Columns.Contains("IdProducto") ? row.Field<int>("IdProducto") : 0,
                    Descripcion = row.Table.Columns.Contains("Descripcion") ? row.Field<string>("Descripcion") : string.Empty,
                    UdMedida = row.Table.Columns.Contains("UdMedida") ? row.Field<string>("UdMedida") : string.Empty,
                    CPBPorPalet = row.Table.Columns.Contains("CPBPorPalet") ? row.Field<double>("CPBPorPalet") : 0,
                    EnvasesPorPalet = row.Table.Columns.Contains("EnvasesPorPalet") ? row.Field<double>("EnvasesPorPalet") : 0,
                    HectolitrosEnvase = row.Table.Columns.Contains("HectolitrosEnvase") ? row.Field<decimal>("HectolitrosEnvase") : 0,
                }).ToList();
        }

        public static EnvasesCajasPaletProducto_DTO MapearTablaDTOEnvasesCajas(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new EnvasesCajasPaletProducto_DTO
                {
                    EnvasesPorPalet = row.Table.Columns.Contains("EnvasesPorPalet") ? row.Field<int>("EnvasesPorPalet") : 0,
                    CajasPorPalet = row.Table.Columns.Contains("CajasPorPalet") ? row.Field<int>("CajasPorPalet") : 0,
                    UOM = row.Table.Columns.Contains("UOM") ? row.Field<string>("UOM") : string.Empty,
                }).First();
        }
    }
}

