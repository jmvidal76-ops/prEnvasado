using MSM_EnvasadoAPI.Models.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Produccion
{
    public class MapperProduccion
    {
        public static List<ProduccionMaquinas_DTO> MapearProduccionMaquinasDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new ProduccionMaquinas_DTO
                {
                    IdParticion = row.Table.Columns.Contains("ID_PARTICION") ? row.Field<string>("ID_PARTICION") : string.Empty,
                    IdProducto = row.Table.Columns.Contains("ID_PRODUCTO") ? row.Field<string>("ID_PRODUCTO") : null,
                    DescripcionProducto = row.Table.Columns.Contains("DESCRIPCION_PRODUCTO") ? row.Field<string>("DESCRIPCION_PRODUCTO") : string.Empty,
                    CantidadProducida = row.Table.Columns.Contains("CONTADOR_PRODUCCION") ? row.Field<int>("CONTADOR_PRODUCCION") : 0,
                    OEE = row.Table.Columns.Contains("OEE") ? row.Field<double?>("OEE") : null,
                    Maquina = new Maquina() { 
                        id = row.Table.Columns.Contains("ID_MAQUINA") ? row.Field<string>("ID_MAQUINA") : string.Empty,
                        tipo = new TipoMaquina() { 
                            nombre = row.Table.Columns.Contains("CLASE") ? row.Field<string>("CLASE") : string.Empty,
                        }
                    }
                }).ToList();
        }
    }
}

