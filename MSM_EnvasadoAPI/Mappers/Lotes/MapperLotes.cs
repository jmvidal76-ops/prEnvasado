using MSM_EnvasadoAPI.Models.Lotes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Lotes
{
    public class MapperLotes
    {
        public static List<Lotes_DTO> MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new Lotes_DTO
                {
                    IdLoteMES = row.Table.Columns.Contains("IdLoteMES") ? row.Field<string>("IdLoteMES") : string.Empty,
                    IdMaterial = row.Table.Columns.Contains("IdMaterial") ? row.Field<string>("IdMaterial") : string.Empty,
                    DescripcionMaterial = row.Table.Columns.Contains("DescripcionMaterial") ? row.Field<string>("DescripcionMaterial") : string.Empty,
                    Ubicacion = row.Table.Columns.Contains("Ubicacion") ? row.Field<string>("Ubicacion") : string.Empty,
                    IdProveedor = row.Table.Columns.Contains("IdProveedor") ? row.Field<string>("IdProveedor") : string.Empty,
                    Proveedor = row.Table.Columns.Contains("Proveedor") ? row.Field<string>("Proveedor") : string.Empty,
                    LoteProveedor = row.Table.Columns.Contains("LoteProveedor") ? row.Field<string>("LoteProveedor") : string.Empty,
                    Cantidad = row.Table.Columns.Contains("Cantidad") ? row.Field<decimal?>("Cantidad") : null,
                    Unidad = row.Table.Columns.Contains("Unidad") ? row.Field<string>("Unidad") : string.Empty,
                    FechaInicioConsumo = row.Table.Columns.Contains("FechaInicioConsumo") ? row.IsNull("FechaInicioConsumo") ? null : row.Field<DateTime?>("FechaInicioConsumo").Value.ToLocalTime() : null,
                    FechaFinConsumo = row.Table.Columns.Contains("FechaFinConsumo") ? row.IsNull("FechaFinConsumo") ? null : row.Field<DateTime?>("FechaFinConsumo").Value.ToLocalTime() : null
                }).ToList();
        }
    }
}

