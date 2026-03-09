using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Cambios;
using MSM_EnvasadoAPI.Models.Cambios;
using MSM_EnvasadoAPI.Queries.Cambios;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Cambios
{
    public class CambiosService : ICambiosService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public CambiosService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        // El generalService es necesario para obtener el color de los semáforos
        public List<Cambios_DTO> ObtenerCambiosFiltro(string idLinea, int idTipoTurno, DateTime fechaTurno, IGeneralService generalService)
        {
            List<Cambios_DTO> result = new List<Cambios_DTO>();
            string query = Cambios_Queries.ObtenerCambiosFiltro;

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
                            result = MapperCambios.MapearTablaListaDTO(table, generalService);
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

