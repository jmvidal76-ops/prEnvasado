using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Lotes;
using MSM_EnvasadoAPI.Models.Lotes;
using MSM_EnvasadoAPI.Queries.Lotes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Lotes
{
    public class LotesService : ILotesService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public LotesService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<Lotes_DTO> ObtenerLotesMateriaPrima(string idWO)
        {
            List<Lotes_DTO> result = new();
            //string query = Lotes_Queries.ObtenerLotesMateriaPrima;
            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand("MES_WO_ObtenerLotesMMPP", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@idWO", idWO);
                        
                        using (SqlDataAdapter da = new SqlDataAdapter())
                        {
                            da.SelectCommand = myCommand;
                            da.Fill(table);
                            result = MapperLotes.MapearTablaListaDTO(table);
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
