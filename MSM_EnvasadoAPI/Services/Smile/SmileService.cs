using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Smile;
using MSM_EnvasadoAPI.Models.Productos;
using MSM_EnvasadoAPI.Models.Smile;
using MSM_EnvasadoAPI.Queries.Smile;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using MSM_EnvasadoAPI.Services.Productos;

namespace MSM_EnvasadoAPI.Services.Smile
{
    public class SmileService: ISmileService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;
        private readonly IProductosService _productosService;

        public SmileService(IConfiguration configuration, IProductosService productosService)
        {
            _configuration = configuration;
            _productosService = productosService;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<SolicitudMision_DTO> ObtenerPeticionesMMPPSmile(DateTime fechaIni, DateTime fechaFin, string idLinea)
        {
            List<SolicitudMision_DTO> result = new();
            string query = Smile_Queries.ObtenerPeticionesMMPPSmile;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@FechaIni", fechaIni);
                        myCommand.Parameters.AddWithValue("@FechaFin", fechaFin);
                        myCommand.Parameters.AddWithValue("@IdLinea", idLinea);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperSmile.MapearTablaListaDTOSmile(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<SolicitudMision_DTO> ObtenerPeticionesMMPPSmilePorParametros(int idSolicitud, string SSCC, string idLinea, string idMaterial)
        {
            List<SolicitudMision_DTO> result = new();
            string query = Smile_Queries.ObtenerPeticionesMMPPSmilePorParametros;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdSolicitud", idSolicitud);
                        myCommand.Parameters.AddWithValue("@SSCC", SSCC);
                        myCommand.Parameters.AddWithValue("@IdLinea", idLinea);
                        myCommand.Parameters.AddWithValue("@IdMaterial", idMaterial);


                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperSmile.MapearTablaListaDTOSmile(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<SolicitudMisionCompletada_DTO> ObtenerSolicitudCompletadaSmile(int idSolicitud)
        {
            List<SolicitudMisionCompletada_DTO> result = new();
            string query = Smile_Queries.ObtenerSolicitudCompletadaSmile;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperSmile.MapearTablaListaDTOCompletadosSmile(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public bool ActualizarEstadoPeticionSmile(long idPeticion, int idEstadoSolicitud, string usuario)
        {
            bool resultado = false;
            string query = Smile_Queries.ActualizarEstadoPeticionSmile;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdSolicitud", idPeticion);
                        myCommand.Parameters.AddWithValue("@IdEstado", idEstadoSolicitud);
                        myCommand.Parameters.AddWithValue("@Usuario", usuario);

                        SqlParameter filasAfectadasParam = new SqlParameter("@FilasAfectadas", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        myCommand.Parameters.Add(filasAfectadasParam);

                        myCommand.ExecuteNonQuery();

                        // Obtener el valor del parámetro de salida
                        int filasAfectadas = (int)filasAfectadasParam.Value;
                        resultado = filasAfectadas > 0;

                        //Ejecutamos procedimiento de envio de solicitudes, para que envie el cambio de estado
                        EnviarSolicitudes();

                        return resultado;
                    }

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

     
        public List<StockSmile_DTO> ObtenerStockMMPPSmile(string idProducto, string idLinea, string idMaterial, string idZona, bool agruparMMPP)
        {
            List<StockSmile_DTO> result = new();
            DataTable table = new();
            SqlDataReader myReader;

            List<MaterialDetalle_DTO> ListaMateriales = new();
            List<string> idMateriales = new();

            try
            {
                // Verificar si IdProducto es null o vacío
                var IdProd = idProducto ?? "";
                var Linea = idLinea ?? "";
                var IdZona = idZona ?? "";
                var Material = idMaterial ?? "";                

                // Inicializar la consulta 
                string query = Smile_Queries.ObtenerStockMMPPSmile;
                string condicionUnidadesDisp = "";
                if (agruparMMPP) //Esto agrupa por IDMATERIAL
                {
                    query = Smile_Queries.ObtenerStockMMPPSmileAgrupado;
                }

                // Si pasamos un material en concreto usamos la query que agrupa resultados por EAN
                if (Material != "")
                {
                    query = Smile_Queries.ObtenerStockMMPPSmileEAN;
                }

                // Si se pasa un IdMaterial explícito, solo usar ese material
                string whereMateriales = "";
                if (!string.IsNullOrEmpty(Material))
                {
                    idMateriales.Add(Material);  // Usar solo el IdMaterial pasado
                }
                // Si no se pasa IdMaterial, obtener los materiales asociados al producto
                else if (!string.IsNullOrEmpty(IdProd))
                {
                    // Obtener la lista de materiales asociados al producto
                    ListaMateriales = _productosService.ObtenerMaterialesProducto(IdProd);

                    // Generar una lista de IdMaterial para filtrar en la consulta
                    idMateriales = ListaMateriales
                        .Where(material => !string.IsNullOrEmpty(material.IdMaterial))
                        .Select(material => material.IdMaterial)
                        .ToList();
                }

                whereMateriales = idMateriales.Any()
                ? $"WHERE m.IdMaterial IN ('{string.Join("','", idMateriales)}')"
                : "";

                // Construir la consulta con los parámetros dinámicos
                if (whereMateriales != "")
                {
                    // Reemplazar el parámetro en la query
                    query = query.Replace("{@Materiales}", whereMateriales);
                }
                // Si no hay producto sacamos todo el stock
                else
                {
                    query = Smile_Queries.ObtenerStockMMPPSmileV2;
                }

                //Condicion para que tenga unidades disponibles
                query = query.Replace("{@UnidadesDisp}", condicionUnidadesDisp);

                //-----------------------------------------------------------------------
                // Obtener el stock filtrado
                using SqlConnection myCon = new(_sqlDataSource);
                using SqlCommand myCommand = new(query, myCon);

                myCommand.Parameters.AddWithValue("@Linea", Linea);
                myCommand.Parameters.AddWithValue("@IdZona", IdZona);


                myCon.Open();
                using (myReader = myCommand.ExecuteReader())
                {
                    table.Load(myReader);
                }

                result = MapperSmile.MapearTablaListaDTOStockSmile(table);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public bool CrearSolicitudSmile(SolicitudMision_DTO solicitud)
        {
            string query = Smile_Queries.CrearSolicitudSmile;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdTipoSolicitud", solicitud.IdTipoSolicitud);
                        myCommand.Parameters.AddWithValue("@IdEstadoSolicitud", solicitud.IdEstadoSolicitud);
                        //myCommand.Parameters.AddWithValue("@Fuente", solicitud.Fuente ?? (object)DBNull.Value);
                        //myCommand.Parameters.AddWithValue("@Destino", solicitud.Destino ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@Prioridad", solicitud.Prioridad);
                        myCommand.Parameters.AddWithValue("@SSCC", solicitud.SSCC ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@IdMaterial", solicitud.IdMaterial ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@EAN", solicitud.EAN ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@Cantidad", solicitud.Cantidad);
                        myCommand.Parameters.AddWithValue("@CantidadRecibida", solicitud.CantidadRecibida);
                        myCommand.Parameters.AddWithValue("@EstadoCalidad", solicitud.EstadoCalidad ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@NotasCambioCalidad", solicitud.NotasCambioCalidad ?? (object)DBNull.Value);
                        myCommand.Parameters.AddWithValue("@CreadoPor", solicitud.CreadoPor ?? (object)DBNull.Value);

                        //ES la linea desde donde hacemos la peticion
                        myCommand.Parameters.AddWithValue("@Linea", solicitud.Fuente ?? (object)DBNull.Value);

                        DateTime utcNow = DateTime.UtcNow;
                        myCommand.Parameters.AddWithValue("@Creado", utcNow);

                        int filasAfectadas = myCommand.ExecuteNonQuery();

                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool EnviarSolicitudes()
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("[sml].[EnviarNuevasSolicitudes]", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public List<MaestroClaseSubClaseMMPPUbicacion_DTO> ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(string idLinea)
        {
            List<MaestroClaseSubClaseMMPPUbicacion_DTO> result = new();

            string query = Smile_Queries.ObtenerDatosMaestroClaseSubClaseMMPPUbicacionLinea;

            DataTable table = new();
            SqlDataReader myReader;
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdLinea", idLinea);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperSmile.MapearTablaListaDTOMaestroClaseSubClaseMMPPUbicacion(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<MaestroClaseSubClaseMMPPUbicacion_DTO> ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(string idlinea, string idMaterial)
        {
            List<MaestroClaseSubClaseMMPPUbicacion_DTO> result = new();

            string query = Smile_Queries.ObtenerDatosMaestroClaseSubClaseMMPPUbicacionMaterial;

            DataTable table = new();
            SqlDataReader myReader;
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdLinea", idlinea);
                        myCommand.Parameters.AddWithValue("@IdMaterial", idMaterial);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperSmile.MapearTablaListaDTOMaestroClaseSubClaseMMPPUbicacion(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }
    }
}
