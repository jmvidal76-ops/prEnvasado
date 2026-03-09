using MSM_EnvasadoAPI.Models.Mermas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Mermas
{
    public class MapperMermas
    {
        public static MermasExcel_DTO MapearMermasExcelDTO(DataSet ds)
        {
            List<MermasExcelRegistro_DTO> registros = new();
            List<MermasExcelContador_DTO> contadores = new();                      

            if (ds.Tables.Count > 0)
            {
                registros = MapearMermasExcelRegistroDTO(ds.Tables[0]);
            }

            if (ds.Tables.Count > 1)
            {
                contadores = MapearMermasExcelContadorDTO(ds.Tables[1]);
            }

            return new MermasExcel_DTO
            {
                Mermas = registros,
                Contadores = contadores
            };
        }

        public static List<MermasExcelRegistro_DTO> MapearMermasExcelRegistroDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new MermasExcelRegistro_DTO
                {
                    Turno = row.Table.Columns.Contains("Turno") ? row.Field<string>("Turno") : string.Empty,
                    Linea = row.Table.Columns.Contains("Linea") ? row.Field<string>("Linea") : string.Empty,
                    Fecha = row.Table.Columns.Contains("Fecha") ? row.Field<DateTime>("Fecha").KindUTC() : DateTime.MinValue,
                    IdMerma = row.Table.Columns.Contains("IdMerma") ? row.Field<int>("IdMerma") : 0,
                    Maquina = row.Table.Columns.Contains("Maquina") ? row.Field<string>("Maquina") : string.Empty,
                    IdProducto = row.Table.Columns.Contains("IdProducto") ? row.Field<int?>("IdProducto") : null,
                    Consumible = row.Table.Columns.Contains("Consumible") ? row.Field<string>("Consumible") : string.Empty,
                    Producto = row.Table.Columns.Contains("Producto") ? row.Field<string>("Producto") : string.Empty,
                    Produccion = row.Table.Columns.Contains("Produccion") ? row.IsNull("Produccion") ? 0 : row.Field<decimal>("Produccion") : 0,
                    Rechazo = row.Table.Columns.Contains("Rechazo") ? row.IsNull("Rechazo") ? 0 : row.Field<decimal>("Rechazo") : 0,
                    Proveedor = row.Table.Columns.Contains("Proveedor") ? row.Field<string>("Proveedor") : string.Empty,
                    CodigoRechazo = row.Table.Columns.Contains("CodigoRechazo") ? row.Field<string>("CodigoRechazo") : string.Empty,
                    Observaciones = row.Table.Columns.Contains("Observaciones") ? row.Field<string>("Observaciones") : string.Empty,
                }
            ).ToList();
        }

        public static List<MermasExcelContador_DTO> MapearMermasExcelContadorDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new MermasExcelContador_DTO
                {
                    IdRegistro = row.Table.Columns.Contains("IdMermaRegistro") ? row.Field<int>("IdMermaRegistro") : 0,
                    FechaTurno = row.Table.Columns.Contains("FechaTurno") ? row.Field<DateTime>("FechaTurno").KindUTC() : DateTime.MinValue,
                    IdTipoTurno = row.Table.Columns.Contains("IdTipoTurno") ? row.Field<int>("IdTipoTurno") : 0,
                    TipoTurno = row.Table.Columns.Contains("TipoTurno") ? row.Field<string>("TipoTurno") : string.Empty,
                    Linea = row.Table.Columns.Contains("Linea") ? row.Field<string>("Linea") : string.Empty,
                    CodigoMaquina = row.Table.Columns.Contains("CodigoMaquina") ? row.Field<string>("CodigoMaquina") : string.Empty,
                    DescripcionMaquina = row.Table.Columns.Contains("DescripcionMaquina") ? row.Field<string>("DescripcionMaquina") : string.Empty,
                    ClaseMaquina = row.Table.Columns.Contains("ClaseMaquina") ? row.Field<string>("ClaseMaquina") : string.Empty,
                    Descripcion = row.Table.Columns.Contains("Descripcion") ? row.Field<string>("Descripcion") : string.Empty,
                    EsProduccion = row.Table.Columns.Contains("EsContadorProduccion") ? row.Field<bool>("EsContadorProduccion") : false,
                    EsRechazo = row.Table.Columns.Contains("EsContadorRechazo") ? row.Field<bool>("EsContadorRechazo") : false,
                    Valor = row.Table.Columns.Contains("Valor") ? row.IsNull("Valor") ? 0 : row.Field<decimal>("Valor") : 0,
                }
            ).ToList();
        }
    }
}

