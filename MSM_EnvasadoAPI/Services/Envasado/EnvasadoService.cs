#nullable enable annotations
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Envasado;
using MSM_EnvasadoAPI.Models.Envasado;
using MSM_EnvasadoAPI.Models.Productos;
using MSM_EnvasadoAPI.Queries.Envasado;
using MSM_EnvasadoAPI.Services.Productos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Envasado
{
    public class EnvasadoService : IEnvasadoService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;
        private readonly IProductosService _productosService;

        public EnvasadoService(IConfiguration configuration, IProductosService productosService)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _productosService = productosService ?? throw new ArgumentNullException(nameof(productosService));
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection") ?? throw new InvalidOperationException("La cadena de conexión 'EnvasadoConnection' no está configurada.");
        }

        public async Task<bool> CrearSolicitudEnvasado(SolicitudEnvasadoMision_DTO solicitud, CancellationToken ct = default)
        {
            string query = Envasado_Queries.CrearSolicitudEnvasado;

            try
            {
                using var con = new SqlConnection(_sqlDataSource);
                using var cmd = new SqlCommand(query, con)
                {
                    CommandType = CommandType.Text,
                    CommandTimeout = 60
                };

                AddInt(cmd, "@IdTipoSolicitud", solicitud.IdTipoSolicitud);
                AddInt(cmd, "@IdEstadoSolicitud", solicitud.IdEstadoSolicitud);                
                AddNVarChar(cmd, "@Linea", solicitud.Fuente, 50);
                AddInt(cmd, "@Prioridad", solicitud.Prioridad);
                AddNVarChar(cmd, "@LoteProveedor", solicitud.LoteProveedor, 64);
                AddNVarChar(cmd, "@IdMaterial", solicitud.IdMaterial, 50);                
                AddInt(cmd, "@Cantidad", solicitud.Cantidad);
                AddInt(cmd, "@CantidadRecibida", solicitud.CantidadRecibida);
                AddNVarChar(cmd, "@EstadoCalidad", solicitud.EstadoCalidad, 50);
                AddNVarChar(cmd, "@NotasCambioCalidad", solicitud.NotasCambioCalidad, 255);
                AddNVarChar(cmd, "@CreadoPor", solicitud.CreadoPor, 50);
                
                AddDateTime(cmd, "@Creado", DateTime.UtcNow);

                await con.OpenAsync(ct).ConfigureAwait(false);
                int rows = await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
                return rows > 0;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {                
                throw new Exception("Error al crear petición MMPP Envasado.", ex);
            }
        }

        public async Task<List<StockEnvasado_DTO>> ObtenerStockMMPPEnvasado(
            string idProducto,
            string idLinea,
            string idMaterial,
            string idZona,
            bool agruparMMPP,
            CancellationToken ct = default)
        {
            var result = new List<StockEnvasado_DTO>();
            var table = new DataTable();

            idProducto ??= string.Empty;
            idLinea ??= string.Empty;
            idZona ??= string.Empty;
            idMaterial ??= string.Empty;

            var listaMateriales = new List<MaterialDetalle_DTO>();
            var idMateriales = new List<string>();

            try
            {
                // Query base
                string query = Envasado_Queries.ObtenerStockMMPPEnvasado;
                string condicionUnidadesDisp = string.Empty;

                if (agruparMMPP)
                    query = Envasado_Queries.ObtenerStockMMPPEnvasadoAgrupado;

                if (!string.IsNullOrEmpty(idMaterial))
                    query = Envasado_Queries.ObtenerStockMMPPEnvasadoLote;

                // Cargar materiales
                if (!string.IsNullOrEmpty(idMaterial))
                {
                    idMateriales.Add(idMaterial);
                }
                else if (!string.IsNullOrEmpty(idProducto))
                {
                    listaMateriales = _productosService.ObtenerMaterialesProducto(idProducto);
                    idMateriales = listaMateriales
                        .Where(m => !string.IsNullOrEmpty(m.IdMaterial))
                        .Select(m => m.IdMaterial)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                }
                
                string whereMateriales = BuildInClauseForMaterials(
                    columnName: "m.IdMaterial",
                    baseParamName: "@Mat",
                    values: idMateriales,
                    paramNames: out var materialParamNames
                );
                
                query = query.Replace("{@Materiales}", whereMateriales);
                query = query.Replace("{@UnidadesDisp}", condicionUnidadesDisp);

                using var con = new SqlConnection(_sqlDataSource);
                using var cmd = new SqlCommand(query, con)
                {
                    CommandType = CommandType.Text,
                    CommandTimeout = 60
                };

                AddNVarChar(cmd, "@Linea", idLinea, 50);
                AddNVarChar(cmd, "@IdZona", idZona, 50);

                // Parámetros dinámicos del IN()
                for (int i = 0; i < materialParamNames.Count; i++)
                {
                    AddNVarChar(cmd, materialParamNames[i], idMateriales[i], 50);
                }

                await con.OpenAsync(ct).ConfigureAwait(false);

                using var reader = await cmd
                    .ExecuteReaderAsync(CommandBehavior.CloseConnection, ct)
                    .ConfigureAwait(false);

                table.Load(reader);

                result = MapperEnvasado.MapearTablaListaDTOStockMMPPEnvasado(table);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener stock MMPP Envasado (async).", ex);
            }

            return result;
        }

        public async Task<List<SolicitudEnvasadoMision_DTO>> ObtenerPeticionesMMPPEnvasado(DateTime fechaIni, DateTime fechaFin, string idLinea, CancellationToken ct = default)
        {
            var result = new List<SolicitudEnvasadoMision_DTO>();
            var query = Envasado_Queries.ObtenerPeticionesMMPPEnvasado;

            using var con = new SqlConnection(_sqlDataSource);
            using var cmd = new SqlCommand(query, con)
            {
                CommandType = CommandType.Text,
                CommandTimeout = 60
            };

            AddDateTime(cmd, "@FechaIni", fechaIni);
            AddDateTime(cmd, "@FechaFin", fechaFin);
            AddNVarChar(cmd, "@IdLinea", idLinea ?? string.Empty, 50);
            
            var table = new DataTable();

            try
            {
                await con.OpenAsync(ct).ConfigureAwait(false);
                using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection, ct).ConfigureAwait(false);
                table.Load(reader);

                result = MapperEnvasado.MapearTablaListaDTOEnvasado(table);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener peticiones MMPP Envasado.", ex);
            }

            return result;
        }

        private static string BuildInClauseForMaterials(string columnName, string baseParamName, List<string> values, out List<string> paramNames)
        {
            paramNames = new List<string>();

            if (values == null || values.Count == 0)
                return string.Empty;

            for (int i = 0; i < values.Count; i++)
            {
                paramNames.Add($"{baseParamName}{i}");
            }

            var inList = string.Join(",", paramNames);
            return $"WHERE {columnName} IN ({inList})";
        }


        private static void AddNVarChar(SqlCommand cmd, string name, string? value, int size)
        {
            var p = cmd.Parameters.Add(name, SqlDbType.NVarChar, size);
            p.Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : value;
        }

        private static void AddInt(SqlCommand cmd, string name, int? value)
        {
            var p = cmd.Parameters.Add(name, SqlDbType.Int);
            p.Value = value.HasValue ? value.Value : DBNull.Value;
        }

        private static void AddDateTime(SqlCommand cmd, string name, DateTime value)
        {
            var p = cmd.Parameters.Add(name, SqlDbType.DateTime);
            p.Value = value;
        }

        public async Task<List<MaestroClasesUbicaciones_DTO>> ObtenerDatos_MaestroClasesUbicaciones(
            string idLinea,
            string idMaterial,
            CancellationToken ct)
        {
            var result = new List<MaestroClasesUbicaciones_DTO>();
            var query = Envasado_Queries.ObtenerDatosMaestroClasesUbicaciones;

            try
            {
                using var myCon = new SqlConnection(_sqlDataSource);
                await myCon.OpenAsync(ct);

                using var myCommand = new SqlCommand(query, myCon);
                myCommand.Parameters.Add("@IdLinea", SqlDbType.VarChar).Value = idLinea;
                myCommand.Parameters.Add("@IdMaterial", SqlDbType.VarChar).Value = idMaterial;

                using var myReader = await myCommand.ExecuteReaderAsync(ct);

                DataTable table = new();
                table.Load(myReader);

                result = MapperEnvasado.MapearTablaListaDTOMaestroClasesUbicaciones(table);
            }
            catch
            {                
                throw;
            }

            return result;
        }

    }
}
