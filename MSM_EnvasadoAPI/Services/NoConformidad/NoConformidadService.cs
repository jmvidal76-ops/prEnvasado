using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.NoConformidad;
using MSM_EnvasadoAPI.Models.NoConformidad;
using MSM_EnvasadoAPI.Queries.NoConformidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.NoConformidad
{
    public class NoConformidadService : INoConformidadService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public NoConformidadService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<NoConformidad_DTO> ObtenerNoConformidades(DateTime fechaDesde, DateTime fechaHasta)
        {
            List<NoConformidad_DTO> result = new List<NoConformidad_DTO>();
            string query = NoConformidad_Queries.ObtenerNoConformidades;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@fechaDesde", fechaDesde);
                        myCommand.Parameters.AddWithValue("@fechaHasta", fechaHasta);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            DataTable table = new();
                            table.Load(myReader);
                            result.AddRange(MapperNoConformidad.MapearTablaListaDTO(table));
                        }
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
