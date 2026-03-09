using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Produccion;
using MSM_EnvasadoAPI.Models.Produccion;
using MSM_EnvasadoAPI.Queries.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Produccion
{
    public class ProduccionService : IProduccionService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public ProduccionService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<ProduccionMaquinas_DTO> ObtenerProduccionMaquinasTurno(int idTurno)
        {
            var result = new List<ProduccionMaquinas_DTO>();
            string query = Produccion_Queries.ObtenerProduccionMaquinasTurno;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.CommandTimeout = 180;
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperProduccion.MapearProduccionMaquinasDTO (table);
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
