using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Mermas;
using MSM_EnvasadoAPI.Models.Mermas;
using MSM_EnvasadoAPI.Queries.Mermas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Mermas
{
    public class MermasService : IMermasService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public MermasService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public MermasExcel_DTO ObtenerMermasExcel(string idLinea, DateTime fechaInicio, DateTime fechaFin)
        {
            DataSet table = new();

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand("MES_Mermas_SELECT_EXCEL", myCon))
                {
                    myCommand.CommandType = CommandType.StoredProcedure;
                    myCommand.Parameters.AddWithValue("@IdLinea", !String.IsNullOrEmpty(idLinea) ? idLinea : DBNull.Value);
                    myCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    myCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (SqlDataAdapter da = new SqlDataAdapter())
                    {
                        da.SelectCommand = myCommand;
                        da.Fill(table);
                        return MapperMermas.MapearMermasExcelDTO(table);
                    }
                }
            }
        }
    }
}
