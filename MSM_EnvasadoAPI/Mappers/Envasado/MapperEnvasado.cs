using MSM_EnvasadoAPI.ExtensionsAPI;
using MSM_EnvasadoAPI.Models.Envasado;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Envasado
{
    public static class MapperEnvasado
    {
        public static List<SolicitudEnvasadoMision_DTO> MapearTablaListaDTOEnvasado(DataTable dt)
        {

            if (dt == null || dt.Rows.Count == 0)
                return new List<SolicitudEnvasadoMision_DTO>();

            // Cache de columnas para mejorar rendimiento
            var columns = dt.Columns.Cast<DataColumn>()
                                    .Select(c => c.ColumnName)
                                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return dt.AsEnumerable().Select(row => new SolicitudEnvasadoMision_DTO
            {
                IdSolicitudMision = row.GetValue<long>("IdSolicitudMision", columns),
                IdTipoSolicitud = row.GetValue<int>("IdTipoSolicitud", columns),
                TipoSolicitudDesc = row.GetStringValue("TipoSolicitudDesc", columns),
                IdEstadoSolicitud = row.GetValue<int>("IdEstadoSolicitud", columns),
                EstadoSolicitudDesc = row.GetStringValue("EstadoSolicitudDesc", columns),
                Fuente = row.GetStringValue("Fuente", columns),
                Destino = row.GetStringValue("Destino", columns),
                Equipo = row.GetStringValue("Equipo", columns),
                NombreEquipo = row.GetStringValue("NombreEquipo", columns),
                Prioridad = row.GetValue<int>("Prioridad", columns),
                LoteProveedor = row.GetStringValue("LoteProveedor", columns),
                IdMaterial = row.GetStringValue("IdMaterial", columns),
                DescripcionMaterial = row.GetStringValue("DescripcionMaterial", columns),                
                Cantidad = row.GetValue<int>("Cantidad", columns),
                CantidadRecibida = row.GetValue<int>("CantidadRecibida", columns),
                EstadoCalidad = row.GetStringValue("EstadoCalidad", columns),
                NotasCambioCalidad = row.GetStringValue("NotasCambioCalidad", columns),
                IdEstadoSolicitudPrevio = row.GetValue<int>("IdEstadoSolicitudPrevio", columns),
                Error = row.GetStringValue("Error", columns),

                Creado = row.GetDateTimeValue("Creado", columns),
                CreadoPor = row.GetStringValue("CreadoPor", columns),
                Actualizado = row.GetDateTimeValue("Actualizado", columns),
                ActualizadoPor = row.GetStringValue("ActualizadoPor", columns)
            }).ToList();
        }

        public static List<StockEnvasado_DTO> MapearTablaListaDTOStockMMPPEnvasado(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                return new List<StockEnvasado_DTO>();

            var columns = dt.Columns.Cast<DataColumn>()
                                    .Select(c => c.ColumnName)
                                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return dt.AsEnumerable().Select(row => new StockEnvasado_DTO
            {
                IdMaterial = row.GetStringValue("IdMaterial", columns),
                DescripcionMaterial = row.GetStringValue("DescripcionMaterial", columns),
                IdClaseMaterial = row.GetStringValue("IdClaseMaterial", columns),
                IdSubClaseMaterial = row.GetStringValue("IdSubClaseMaterial", columns),
                IdProveedor = row.GetValue<int>("IdProveedor", columns),
                DescripcionProveedor = row.GetStringValue("DescripcionProveedor", columns),
                IdStock = row.GetValue<int>("IdStock", columns),
                PaletsDisponibles = row.GetValue<int?>("PaletsDisponibles", columns),
                UnidadesDisponibles = row.GetValue<int?>("UnidadesDisponibles", columns),
                UnidadesSolicitadas = row.GetValue<int?>("UnidadesSolicitadas", columns),
                CalculoPalets = row.GetStringValue("CalculoPalets", columns),
                EAN = row.GetStringValue("EAN", columns),
                LoteProveedor = row.GetStringValue("LoteProveedor", columns),
                FechaCaducidad = row.GetValue<DateTime?>("FechaCaducidad", columns),
                FechaEntradaPlanta = row.GetValue<DateTime?>("FechaEntradaPlanta", columns),
                Creado = row.GetDateTimeValue("Creado", columns)?.ToLocalTime(),
                CreadoPor = row.GetStringValue("CreadoPor", columns),
                Actualizado = row.GetDateTimeValue("Actualizado", columns)?.ToLocalTime(),
                ActualizadoPor = row.GetStringValue("ActualizadoPor", columns)

            }).ToList();
        }
        public static List<MaestroClasesUbicaciones_DTO> MapearTablaListaDTOMaestroClasesUbicaciones(DataTable dt)
        {
            return dt.AsEnumerable().Select(row => new MaestroClasesUbicaciones_DTO
            {
                Id = row.Table.Columns.Contains("IdMaestroClasesUbicaciones") && !row.IsNull("IdMaestroClasesUbicaciones") ? row.Field<int>("IdMaestroClasesUbicaciones") : 0,
                IdLinea = row.Table.Columns.Contains("IdLinea") && !row.IsNull("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                IdZona = row.Table.Columns.Contains("IdZona") && !row.IsNull("IdZona") ? row.Field<string>("IdZona") : string.Empty,
                IdClaseMMPP = row.Table.Columns.Contains("IdClaseMMPP") && !row.IsNull("IdClaseMMPP") ? row.Field<string>("IdClaseMMPP") : string.Empty,
                IdSubClaseMMPP = row.Table.Columns.Contains("IdSubClaseMMPP") && !row.IsNull("IdSubClaseMMPP") ? row.Field<string>("IdSubClaseMMPP") : string.Empty,
                IdUbicacionPeticion = row.Table.Columns.Contains("IdUbicacionPeticion") && !row.IsNull("IdUbicacionPeticion") ? row.Field<int>("IdUbicacionPeticion") : 0,
                //UbicacionPeticion = row.Table.Columns.Contains("UbicacionPeticion") && !row.IsNull("UbicacionPeticion") ? row.Field<string>("UbicacionPeticion") : string.Empty,
                //NombreUbicacionPeticion = row.Table.Columns.Contains("NombreUbicacionPeticion") && !row.IsNull("NombreUbicacionPeticion") ? row.Field<string>("NombreUbicacionPeticion") : string.Empty,
                //IdZonaUbicacionPeticion = row.Table.Columns.Contains("IdZonaUbicacionPeticion") && !row.IsNull("IdZonaUbicacionPeticion") ? row.Field<string>("IdZonaUbicacionPeticion") : string.Empty,
                //IdLineaPeticion = row.Table.Columns.Contains("IdLineaPeticion") && !row.IsNull("IdLineaPeticion") ? row["IdLineaPeticion"].ToString() : string.Empty,
                //IdUbicacionCreacionLote = row.Table.Columns.Contains("IdUbicacionCreacionLote") && !row.IsNull("IdUbicacionCreacionLote") ? row.Field<int>("IdUbicacionCreacionLote") : 0,
                //UbicacionCreacion = row.Table.Columns.Contains("UbicacionCreacion") && !row.IsNull("UbicacionCreacion") ? row.Field<string>("UbicacionCreacion") : string.Empty,
                //NombreUbicacionCreacion = row.Table.Columns.Contains("NombreUbicacionCreacion") && !row.IsNull("NombreUbicacionCreacion") ? row.Field<string>("NombreUbicacionCreacion") : string.Empty,
                //IdLineaCreacion = row.Table.Columns.Contains("IdLineaCreacion") && !row.IsNull("IdLineaCreacion") ? row["IdLineaCreacion"].ToString() : string.Empty,
                //IdUbicacionDevolucion = row.Table.Columns.Contains("IdUbicacionDevolucion") && !row.IsNull("IdUbicacionDevolucion") ? row.Field<int>("IdUbicacionDevolucion") : 0,
                //UbicacionDevolucion = row.Table.Columns.Contains("UbicacionDevolucion") && !row.IsNull("UbicacionDevolucion") ? row.Field<string>("UbicacionDevolucion") : string.Empty,
                //NombreUbicacionDevolucion = row.Table.Columns.Contains("NombreUbicacionDevolucion") && !row.IsNull("NombreUbicacionDevolucion") ? row.Field<string>("NombreUbicacionDevolucion") : string.Empty,
                //IdLineaDevolucion = row.Table.Columns.Contains("IdLineaDevolucion") && !row.IsNull("IdLineaDevolucion") ? row["IdLineaDevolucion"].ToString() : string.Empty,
                Creado = row.Table.Columns.Contains("Creado") && !row.IsNull("Creado") ? row.Field<DateTime>("Creado").ToLocalTime() : DateTime.Now,
                CreadoPor = row.Table.Columns.Contains("CreadoPor") && !row.IsNull("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                Actualizado = row.Table.Columns.Contains("Actualizado") && !row.IsNull("Actualizado") ? row.Field<string>("Actualizado") : string.Empty,
                ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") && !row.IsNull("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty,
            }).ToList();
        }
    }
}