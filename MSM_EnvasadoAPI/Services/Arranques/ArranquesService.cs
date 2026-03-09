using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Arranques;
using MSM_EnvasadoAPI.Models.Arranques;
using MSM_EnvasadoAPI.Queries.Arranques;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Arranques
{
    public class ArranquesService : IArranquesService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public ArranquesService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        // El generalService es necesario para obtener el color de los semáforos
        public List<Arranques_DTO> ObtenerArranquesFiltro(string idLinea, int idTipoTurno, DateTime fechaTurno, IGeneralService generalService)
        {
            List<Arranques_DTO> result = new List<Arranques_DTO>();
            string query = Arranques_Queries.ObtenerArranquesFiltro;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idLinea", idLinea);
                        myCommand.Parameters.AddWithValue("@idTipoTurno", idTipoTurno);
                        myCommand.Parameters.AddWithValue("@fechaTurno", fechaTurno);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperArranques.MapearTablaListaDTO(table, generalService);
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
