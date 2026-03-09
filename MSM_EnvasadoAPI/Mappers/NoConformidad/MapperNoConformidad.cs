using MSM_EnvasadoAPI.Models.NoConformidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.NoConformidad
{
    public class MapperNoConformidad
    {
        public static List<NoConformidad_DTO> MapearTablaListaDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new NoConformidad_DTO
                {
                    IdNoConformidad = row.Table.Columns.Contains("IdNoConformidad") ? row.Field<long>("IdNoConformidad") : 0,
                    IdProduccion = row.Table.Columns.Contains("IdProduccion") ? row.Field<long>("IdProduccion") : 0,
                    SSCC = row.Table.Columns.Contains("SSCC") ? row.Field<string>("SSCC") : string.Empty,
                    NumeroLinea = (byte)(row.Table.Columns.Contains("NumeroLinea") ? row.Field<byte>("NumeroLinea") : 0),
                    Producto = row.Table.Columns.Contains("Producto") ? row.Field<string>("Producto") : string.Empty,
                    LoteJDE = row.Table.Columns.Contains("LoteJDE") ? row.Field<string>("LoteJDE") : string.Empty,
                    FechaCreacion = row.Table.Columns.Contains("FechaCreacion") ? row.Field<DateTime>("FechaCreacion").KindUTC() : DateTime.UtcNow,
                    FechaProduccion = row.Table.Columns.Contains("FechaProduccion") ? row.Field<DateTime>("FechaProduccion").KindUTC() : DateTime.UtcNow,
                    FechaNoConformidad = row.Table.Columns.Contains("FechaNoConformidad") ? row.Field<DateTime>("FechaNoConformidad").KindUTC() : DateTime.UtcNow,
                    IdOrden = row.Table.Columns.Contains("IdOrden") ? row.Field<string>("IdOrden") : string.Empty,
                    IdParticion = row.Table.Columns.Contains("IdParticion") ? row.Field<string>("IdParticion") : string.Empty,
                    IdTurno = row.Table.Columns.Contains("IdTurno") ? row.Field<long>("IdTurno") : 0,
                    Activo = row.Table.Columns.Contains("Activo") ? row.Field<bool>("Activo") : true,
                    Creado = row.Table.Columns.Contains("Creado") ? row.Field<DateTime>("Creado").KindUTC() : DateTime.UtcNow,
                    CreadoPor = row.Table.Columns.Contains("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                    Actualizado = row.Table.Columns.Contains("Actualizado") ? row.Field<DateTime>("Actualizado").KindUTC() : DateTime.UtcNow,
                    ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty
                }).ToList();
        }
    }
}
