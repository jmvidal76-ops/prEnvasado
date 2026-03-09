using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.AccionCorrectivaTurno;
using MSM_EnvasadoAPI.Models.AccionCorrectivaTurno;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Queries.AccionCorrectivaTurno;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.AccionCorrectivaTurno
{
    public class AccionCorrectivaTurnoService : IAccionCorrectivaTurnoService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public AccionCorrectivaTurnoService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public int CrearAccionesCorrectivasAuto(int idTurno, string creadoPor)
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("MES_AccionCorrectivaTurnoEnvasado_CREATION", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@IdTurno", idTurno);
                        myCommand.Parameters.AddWithValue("@CreadoPor", creadoPor ?? "PORTAL_MES");

                        var returnParam = new SqlParameter("@returnVal", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        myCommand.Parameters.Add(returnParam);

                        myCommand.ExecuteNonQuery();

                        int returnValue = (int)myCommand.Parameters["@returnVal"].Value;

                        return returnValue;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<AccionCorrectivaTurno_DTO> ObtenerAccionCorrectivaTurno(int idTurno)
        {
            List<AccionCorrectivaTurno_DTO> result = new();
            string query = AccionCorrectivaTurno_Queries.ObtenerAccionesCorrectivasTurno;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdTurno", idTurno);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperAccionCorrectivaTurno.MapearTablaListaDTO(table);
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

        public List<AccionCorrectivaTurno_DTO> ObtenerAccionCorrectivaFiltro(string idLinea, DateTime inicio, DateTime fin)
        {
            List<AccionCorrectivaTurno_DTO> result = new();
            string query = AccionCorrectivaTurno_Queries.ObtenerAccionesCorrectivasFiltro;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdLinea", idLinea == null ? DBNull.Value : idLinea);
                        myCommand.Parameters.AddWithValue("@FechaInicio", inicio);
                        myCommand.Parameters.AddWithValue("@FechaFin", fin);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperAccionCorrectivaTurno.MapearTablaListaDTO(table);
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

        public int CrearAccionCorrectivaManual(AccionCorrectivaTurno_DTO accion)
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("MES_AccionCorrectivaTurnoEnvasado_INSERT", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@IdTurno", accion.TurnoId);
                        myCommand.Parameters.AddWithValue("@MaquinaId", accion.MaquinaId == null ? DBNull.Value : accion.MaquinaId);
                        myCommand.Parameters.AddWithValue("@ParoId", accion.ParoId == null ? DBNull.Value : accion.ParoId);
                        myCommand.Parameters.AddWithValue("@Responsable", accion.Responsable ?? "");
                        myCommand.Parameters.AddWithValue("@Observaciones", accion.Observaciones ?? "");
                        myCommand.Parameters.AddWithValue("@AccionRealizada", accion.AccionRealizada ?? "");
                        myCommand.Parameters.AddWithValue("@CreadoPor", accion.CreadoPor ?? "PORTAL_MES");

                        var returnParam = new SqlParameter("@returnVal", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        myCommand.Parameters.Add(returnParam);

                        myCommand.ExecuteNonQuery();

                        int returnValue = (int)myCommand.Parameters["@returnVal"].Value;

                        return returnValue;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool BorrarAccionCorrectivaTurno(int idTurno)
        {
            string query = AccionCorrectivaTurno_Queries.BorrarAccionesCorrectivasTurno;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdTurno", idTurno);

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

        public bool BorrarAccionCorrectiva(int idAccionCorrectiva)
        {
            string query = AccionCorrectivaTurno_Queries.BorrarAccionCorrectiva;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdAccionCorrectiva", idAccionCorrectiva);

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

        public bool EditarAccionCorrectivaTurno(AccionCorrectivaTurno_DTO datos, string actualizadoPor)
        {
            string query = AccionCorrectivaTurno_Queries.EditarAccionCorrectivaTurno;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdAccionCorrectiva", datos.Id);
                        myCommand.Parameters.AddWithValue("@Responsable", datos.Responsable);
                        myCommand.Parameters.AddWithValue("@AccionRealizada", datos.AccionRealizada);
                        myCommand.Parameters.AddWithValue("@Estado", datos.Estado);
                        myCommand.Parameters.AddWithValue("@Observaciones", datos.Observaciones ?? string.Empty);
                        myCommand.Parameters.AddWithValue("@MaquinaId", string.IsNullOrEmpty(datos.MaquinaId) ? DBNull.Value : datos.MaquinaId);
                        myCommand.Parameters.AddWithValue("@ActualizadoPor", actualizadoPor ?? "ENVASADO_API");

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

        public bool PatchAccionCorrectivaTurno(List<MPatchOperation> datos, string actualizadoPor)
        {

            try
            {
                string queryBase = AccionCorrectivaTurno_Queries.PatchAccionCorrectivaTurno;

                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    foreach (var pd in datos)
                    {
                        pd.Patches.Add(new MPatch()
                        {
                            Path = "/ActualizadoPor",
                            Op = PatchOperation.Replace,
                            Value = actualizadoPor ?? "ENVASADO_API"
                        });
                        var patchQuery = Utils.CreatePatchQuery(queryBase, pd, "IdAccionCorrectiva");

                        using (SqlCommand myCommand = new SqlCommand(patchQuery.Item1, myCon))
                        {

                            foreach (var p in patchQuery.Item2)
                            {
                                myCommand.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
                            }

                            myCommand.ExecuteNonQuery();
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool EditarAccionCorrectivaTurnoPorParo(int idParo, string actualizadoPor)
        {
            string query = AccionCorrectivaTurno_Queries.EditarAccionCorrectivaTurnoPorParo;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdParo", idParo);
                        myCommand.Parameters.AddWithValue("@ActualizadoPor", actualizadoPor ?? "ENVASADO_API");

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

        public List<AccionCorrectivaEmail_DTO> ObtenerAccionCorrectivaEmails()
        {
            List<AccionCorrectivaEmail_DTO> result = new();
            string query = AccionCorrectivaTurno_Queries.ObtenerDestinatariosEmail;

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
                            result = MapperAccionCorrectivaTurno.MapearTablaListaEmailsDTO(table);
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
