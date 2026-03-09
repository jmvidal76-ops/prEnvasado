using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.ParosPerdidas;
using MSM_EnvasadoAPI.Models.ParosPerdidas;
using MSM_EnvasadoAPI.Queries.ParosPerdidas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.ParosPerdidas
{
    public class ParosPerdidasService: IParosPerdidasService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public ParosPerdidasService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public decimal ObtenerPorcentajeSinJustificar(int idTurno)
        {
            decimal result = 0;
            string query = ParosPerdidas_Queries.ObtenerPorcentajeSinJustificar;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = table.Rows.Count > 0 && !table.Rows[0].IsNull("PorcentajeSinJustificar") ? Convert.ToDecimal(table.Rows[0]["PorcentajeSinJustificar"]) : 0;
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

        public List<ParosPerdidasRelevoTurno_DTO> ObtenerRelevoTurno(int idTurno, bool porDuracion)
        {
            List<ParosPerdidasRelevoTurno_DTO> result = new List<ParosPerdidasRelevoTurno_DTO>();

            DataTable table = new();

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();
                using (SqlCommand myCommand = new SqlCommand("MES_ParosPerdidasRelevoTurno_GET", myCon))
                {
                    myCommand.CommandType = CommandType.StoredProcedure;
                    myCommand.CommandTimeout = 60;
                    myCommand.Parameters.AddWithValue("@IdTurno", idTurno);
                    myCommand.Parameters.AddWithValue("@PorDuracion", porDuracion);
                    using (SqlDataReader myReader = myCommand.ExecuteReader())
                    {
                        table.Load(myReader);
                        result = MapperParosPerdidas.MapearParosPerdidasRelevoTurno(table, porDuracion);
                    }
                }
            }

            return result;
        }
    }
}
