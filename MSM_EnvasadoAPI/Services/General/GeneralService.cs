using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.General;
using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.General
{
    public class GeneralService: IGeneralService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        private List<SemaforoColor_DTO> ColoresSemaforo;

        public GeneralService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<SemaforoColor_DTO> ObtenerColoresSemaforo()
        {
            List<SemaforoColor_DTO> lista = new List<SemaforoColor_DTO>();
            string query = "SELECT IdSemaforoColor, Color, DescColor FROM SemaforoColor";

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            lista = MapperSemaforoColor.MapearTablaListaDTO(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return lista;
        }  
        
        public string ObtenerColorSemaforo(SemaforoColor color)
        {
            if (ColoresSemaforo == null || ColoresSemaforo.Count == 0)
            {
                ColoresSemaforo = ObtenerColoresSemaforo();
            }

            return ColoresSemaforo.Find(s => s.Descripcion.ToUpper().Replace(" ", "_") == color.ToString()).Color ?? "";
        }

        public string ObtenerEnlaceExterno(int idEnlace)
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    using (SqlCommand comando = new SqlCommand("[MES_ObtenerEnlaceExterno]", myCon))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@idEnlace", idEnlace);

                        using (SqlDataAdapter da = new SqlDataAdapter(comando))
                        {
                            myCon.Open();
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            return dt.Rows[0]["Url"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Color_DTO> ObtenerExcelMarcaColor()
        {
            List<Color_DTO> lista = new List<Color_DTO>();
            string query = "SELECT IdExcelMarcaColor, Marca, Color FROM ExcelMarcaColor";

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            lista = MapperClaveValor.MapearTablaListaDTOExcelMarcaColor(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return lista;
        }
    }
}
