using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Turnos;
using MSM_EnvasadoAPI.Models.Turnos;
using MSM_EnvasadoAPI.Queries.Turnos;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MSM_EnvasadoAPI.Services.Turnos
{
    public class TurnosService: ITurnosService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public TurnosService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<ConsolidadoTurnos_DTO> ObtenerTurnosConsolidados(string linea, string fechaInicio, string fechaFin, bool turnosNoPlanif, IGeneralService generalService)
        {
            List<ConsolidadoTurnos_DTO> result = new();
            string query = Turnos_Queries.ObtenerConsolidadoTurnos;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@linea", linea);
                        myCommand.Parameters.AddWithValue("@fechaInicio", Convert.ToDateTime(fechaInicio));
                        myCommand.Parameters.AddWithValue("@fechaFin", Convert.ToDateTime(fechaFin));
                        myCommand.Parameters.AddWithValue("@turnosNoPlanif", turnosNoPlanif);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperConsolidadoTurnos.MapearTablaListaDTO(table, generalService);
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

        public bool ActualizarComentarioTurno(ConsolidadoTurnos_DTO datos)
        {
            string query = Turnos_Queries.ActualizarComentarioTurno;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", datos.IdTurno);
                        myCommand.Parameters.AddWithValue("@comentario", datos.Comentario != null ? datos.Comentario : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@idConsolidadoTurno", datos.IdConsolidadoTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch 
            {
                return false;
            }

            return true;
        }

        public bool ActualizarFechaModifRecalculoIC(ConsolidadoTurnos_DTO datos)
        {
            string query = datos.IdTurno == 0 ? Turnos_Queries.ActualizarFechaModifRecalculoICPorLineaFechaTipoTurno : Turnos_Queries.ActualizarFechaModifRecalculoICPorIdTurno;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        if (datos.IdTurno == 0)
                        {
                            myCommand.Parameters.AddWithValue("@linea", datos.IdLinea);
                            myCommand.Parameters.AddWithValue("@fechaTurno", datos.FechaTurno);
                            myCommand.Parameters.AddWithValue("@idTipoTurno", datos.IdTipoTurno);
                        }
                        else 
                        { 
                            myCommand.Parameters.AddWithValue("@idTurno", datos.IdTurno);
                        }
                        
                        var fechaParam = myCommand.Parameters.AddWithValue("@fechaModifRecalculoIC", datos.FechaModifRecalculoIC == null ? DBNull.Value : datos.FechaModifRecalculoIC);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public float ObtenerDuracionTurno(int idTurno)
        {
            float result = 0;
            string query = Turnos_Queries.ObtenerDuracionTurno;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = Convert.ToSingle(table.Rows[0]["Duracion"]);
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

        public string ObtenerSemaforoTurno(int idTurno)
        {
            string result = "";
            string query = Turnos_Queries.ObtenerSemaforoTurno;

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
                            result = table.Rows.Count > 0 && !table.Rows[0].IsNull("SemaforoColor") ? Convert.ToString(table.Rows[0]["SemaforoColor"]) : "";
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

        public string ObtenerSemaforoArranqueWOTurno(int idTurno, IGeneralService generalService)
        {
            string result = "";
            string query = Turnos_Queries.ObtenerSemaforoArranqueWOTurno;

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
                            int arranqueWO = table.Rows.Count > 0 && !table.Rows[0].IsNull("ArranqueWO") ? Convert.ToInt32(table.Rows[0]["ArranqueWO"]) : 2;
                            result = arranqueWO == 1 ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.VERDE) : arranqueWO == 0 ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.ROJO) : "";                            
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
        
        public string ObtenerSemaforoFinalizacionWOTurno(int idTurno, IGeneralService generalService)
        {
            string result = "";
            string query = Turnos_Queries.ObtenerSemaforoFinalizacionWOTurno;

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
                            int finalizacionWO = table.Rows.Count > 0 && !table.Rows[0].IsNull("FinalizacionWO") ? Convert.ToInt32(table.Rows[0]["FinalizacionWO"]) : 2;
                            result = finalizacionWO == 1 ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.VERDE) : finalizacionWO == 0 ? generalService.ObtenerColorSemaforo(Models.General.SemaforoColor.ROJO) : "";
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

        public string ObtenerComentarioTurno(int idTurno)
        {
            string result = "";
            string query = Turnos_Queries.ObtenerComentarioTurno;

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
                            result = table.Rows.Count > 0 && !table.Rows[0].IsNull("Comentario") ? Convert.ToString(table.Rows[0]["Comentario"]) : "";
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

        public bool ActualizarOEEObjetivoCriticoTurno(ConsolidadoTurnos_DTO datos)
        {
            string query = Turnos_Queries.ActualizarOEEObjetivoCriticoPorIdTurno;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", datos.IdTurno);
                        myCommand.Parameters.AddWithValue("@oeeObjetivo", datos.OEEObjetivo);
                        myCommand.Parameters.AddWithValue("@oeeCritico", datos.OEECritico);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public ConsolidadoTurnos_DTO ObtenerConsolidadoTurnosPorLineaFechaTipoTurno(string linea, string fecha, int idTipoTurno, IGeneralService generalService)
        {
            List<ConsolidadoTurnos_DTO> result = new();
            string query = Turnos_Queries.ObtenerConsolidadoTurnosPorLineaFechaTipoTurno;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@linea", linea);
                        myCommand.Parameters.AddWithValue("@fechaTurno", Convert.ToDateTime(fecha));
                        myCommand.Parameters.AddWithValue("@idTipoTurno", idTipoTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperConsolidadoTurnos.MapearTablaListaDTO(table, generalService);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result.Count > 0 ? result[0] : null;
        }

        public bool CrearConsolidadoTurno(ConsolidadoTurnos_DTO datos)
        {
            string query = Turnos_Queries.CrearConsolidadoTurno;

            DataTable table = new ();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", datos.IdTurno);
                        myCommand.Parameters.AddWithValue("@linea", datos.IdLinea);
                        myCommand.Parameters.AddWithValue("@fechaTurno", datos.FechaTurno);
                        myCommand.Parameters.AddWithValue("@inicioTurno", datos.InicioTurno);
                        myCommand.Parameters.AddWithValue("@finTurno", datos.FinTurno);
                        myCommand.Parameters.AddWithValue("@idTipoTurno", datos.IdTipoTurno);
                        myCommand.Parameters.AddWithValue("@oeeCritico", datos.OEECritico);
                        myCommand.Parameters.AddWithValue("@oeeObjetivo", datos.OEEObjetivo);
                        myCommand.Parameters.AddWithValue("@ic", datos.IC);
                        myCommand.Parameters.AddWithValue("@tiempoVaciadoTren", datos.TiempoVaciadoTren);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool ActualizarIdTurno(ConsolidadoTurnos_DTO datos)
        {
            string query = Turnos_Queries.ActualizarIdTurno;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idConsolidadoTurno", datos.IdConsolidadoTurno);
                        myCommand.Parameters.AddWithValue("@idTurno", datos.IdTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public TurnosOEE_DTO ObtenerTurnoOEE(int idTurno)
        {
            TurnosOEE_DTO result = new();
            string query = Turnos_Queries.ObtenerTurnoOEE;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperTurnosOEE.MapearTablaListaDTO(table);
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

        public bool ActualizarConsolidadoTurno(ConsolidadoTurnos_DTO datos)
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    using (var command = new SqlCommand("[MES_ConsolidadoTurnos_Actualizar]", myCon))
                    {
                        command.Parameters.AddWithValue("@turnoId", datos.IdTurno);
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 60;
                        myCon.Open();
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SqlCommand("[MES_ConsolidadoTurnos_ActualizarSemaforo]", myCon))
                    {
                        command.Parameters.AddWithValue("@turnoId", datos.IdTurno);
                        command.CommandType = CommandType.StoredProcedure;
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool ActualizarICPorLineaGrupo(ConsolidadoTurnos_DTO datos)
        {
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    using (SqlCommand myCommand = new SqlCommand("[MES_ConsolidadoTurnos_ActualizarICPorLineaGrupo]", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@idLinea", datos.IdLinea);
                        myCommand.Parameters.AddWithValue("@grupoIC", datos.GrupoIC);
                        SqlParameter returnParam = new("@Result", SqlDbType.Int);
                        returnParam.Direction = ParameterDirection.ReturnValue;
                        myCommand.Parameters.Add(returnParam);

                        myCon.Open();
                        myCommand.ExecuteNonQuery();

                        return Convert.ToBoolean(returnParam.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar el IC " + ex.Message);
            }
        }

        public int ObtenerIdTurnoAnterior(int idTurno)
        {
            int result = 0;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("[MES_ConsolidadoTurnos_ObtenerIdTurnoAnterior]", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = table.Rows.Count > 0 ? Convert.ToInt32(table.Rows[0]["IdTurno"]) : 0;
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
        
        public int ObtenerIdTurnoAnteriorFechaLinea(string idLinea, DateTime fecha)
        {
            int result = 0;
            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("[MES_ConsolidadoTurnos_ObtenerIdTurnoAnterior_PorFechaLinea]", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@idLinea", idLinea);
                        myCommand.Parameters.AddWithValue("@fecha", fecha);

                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = table.Rows.Count > 0 ? Convert.ToInt32(table.Rows[0]["IdTurno"]) : 0;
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

        public List<TurnosConBreak_DTO> ObtenerTurnosConBreaks(int? idTurno, string idLinea, DateTime? fechaActual, DateTime? fechaInicio, DateTime? fechaFin)
        {
            List<TurnosConBreak_DTO> result = new List<TurnosConBreak_DTO>();
            string query = Turnos_Queries.ObtenerTurnosBreak;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno != null? idTurno : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@idLinea", idLinea != null ? idLinea : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@fechaActual", fechaActual != null ? fechaActual : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@fechaInicio", fechaInicio != null ? fechaInicio : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@fechaFin", fechaFin != null ? fechaFin : DBNull.Value);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperTurnos.MapearTablaListaTurnosConBreakDTO(table);

                            return result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }            
        }

        public TurnosConBreak_DTO ObtenerTurnoConBreakConsecutivo(bool anterior, int? idTurno, string idLinea, DateTime? fechaActual)
        {
            string query = Turnos_Queries.ObtenerTurnoBreakConsecutivo.Replace("#ORDER_DIRECTION#", anterior ? "DESC" : "ASC");

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@anterior", anterior);
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno != null ? idTurno : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@idLinea", idLinea != null ? idLinea : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@fechaActual", fechaActual != null ? fechaActual : DBNull.Value);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            var result = MapperTurnos.MapearTablaListaTurnosConBreakDTO(table);

                            if (result.Count > 0)
                            {
                                return result[0];
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ConsolidadoTurnos_DTO ObtenerConsolidadoTurnosPorIdTurno(int idTurno, IGeneralService generalService)
        {
            List<ConsolidadoTurnos_DTO> result = new();
            string query = Turnos_Queries.ObtenerConsolidadoTurnosPorIdTurno;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTurno", idTurno);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperConsolidadoTurnos.MapearTablaListaDTO(table, generalService);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result.Count > 0 ? result[0] : null;
        }

        public RelevoTurnoOficiales_DTO ObtenerRelevoTurnoOficiales(int idConsolidadoTurno, string idZona)
        {
            RelevoTurnoOficiales_DTO result = null;
            string query = Turnos_Queries.ObtenerRelevoTurnoOficiales;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdConsolidadoTurno", idConsolidadoTurno);
                        myCommand.Parameters.AddWithValue("@IdZona", idZona);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            if (myReader.Read()) 
                            {
                                result = new RelevoTurnoOficiales_DTO
                                {
                                    Id = Convert.ToInt32(myReader["Id"]),
                                    IdConsolidadoTurno = Convert.ToInt64(myReader["IdConsolidadoTurno"]),
                                    IdLinea = myReader["IdLinea"].ToString(),
                                    IdZona = myReader["IdZona"].ToString(),
                                    IdTurno = Convert.ToInt32(myReader["IdTurno"]),
                                    IdTipoTurno = Convert.ToInt32(myReader["IdTipoTurno"]),
                                    Oficial = myReader["Oficial"].ToString(),
                                    Notas = myReader["Notas"] != DBNull.Value ? myReader["Notas"].ToString() : null,
                                    FechaTurno = Convert.ToDateTime(myReader["FechaTurno"]),
                                    InicioTurno = Convert.ToDateTime(myReader["InicioTurno"]),
                                    FinTurno = Convert.ToDateTime(myReader["FinTurno"]),
                                    FechaAlta = Convert.ToDateTime(myReader["FechaAlta"]),
                                    FechaMod = Convert.ToDateTime(myReader["FechaMod"])
                                };
                            }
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

        public List<RelevoTurnoOficiales_DTO> ObtenerRelevosTurnosOficiales(string idLinea, string idZona, DateTime fechaDesde, DateTime fechaHasta)
        {
            var result = new List<RelevoTurnoOficiales_DTO>();
            string query = Turnos_Queries.ObtenerRelevosTurnosOficiales;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open(); 

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdLinea", idLinea ?? string.Empty);
                        myCommand.Parameters.AddWithValue("@IdZona", idZona ?? string.Empty);
                        myCommand.Parameters.AddWithValue("@FechaDesde", fechaDesde);
                        myCommand.Parameters.AddWithValue("@FechaHasta", fechaHasta);

                        using (SqlDataReader myReader = myCommand.ExecuteReader()) 
                        {
                            while (myReader.Read()) 
                            {
                                result.Add(new RelevoTurnoOficiales_DTO
                                {
                                    Id = Convert.ToInt32(myReader["Id"]),
                                    IdConsolidadoTurno = Convert.ToInt64(myReader["IdConsolidadoTurno"]),
                                    IdLinea = myReader["IdLinea"].ToString(),
                                    IdZona = myReader["IdZona"].ToString(),
                                    IdTurno = Convert.ToInt32(myReader["IdTurno"]),
                                    IdTipoTurno = Convert.ToInt32(myReader["IdTipoTurno"]),
                                    Oficial = myReader["Oficial"].ToString(),
                                    Notas = myReader["Notas"] != DBNull.Value ? myReader["Notas"].ToString() : null,
                                    FechaTurno = Convert.ToDateTime(myReader["FechaTurno"]),
                                    InicioTurno = Convert.ToDateTime(myReader["InicioTurno"]),
                                    FinTurno = Convert.ToDateTime(myReader["FinTurno"]),
                                    FechaAlta = Convert.ToDateTime(myReader["FechaAlta"]),
                                    FechaMod = Convert.ToDateTime(myReader["FechaMod"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los relevos de turnos de oficiales: " + ex.Message);
            }

            return result;
        }



        public string ActualizarRelevoTurnoOficiales(long idConsolidadoTurno, string idZona, string notas, string oficial)
        {
            string resultado = "";
            string query = Turnos_Queries.ActualizarRelevoTurnoOficiales;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdConsolidadoTurno", idConsolidadoTurno);
                        myCommand.Parameters.AddWithValue("@IdZona", idZona);
                        myCommand.Parameters.AddWithValue("@Notas", string.IsNullOrEmpty(notas) ? (object)DBNull.Value : notas);
                        myCommand.Parameters.AddWithValue("@Oficial", string.IsNullOrEmpty(oficial) ? (object)DBNull.Value : oficial);

                        // Parámetro de salida
                        SqlParameter filasAfectadasParam = new SqlParameter("@FilasAfectadas", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        myCommand.Parameters.Add(filasAfectadasParam);

                        // Ejecutar el procedimiento almacenado
                        myCommand.ExecuteNonQuery();

                        // Obtener el valor del parámetro de salida
                        int filasAfectadas = (int)filasAfectadasParam.Value;
                        if(filasAfectadas == 0)
                        {
                            resultado = "No se ha encontrado registro para actualizar." + " / IdConsolidadoTurno: " + idConsolidadoTurno + " IdZona: " + idZona +
                                        " Oficial: " + oficial + " Notas: " + notas; ;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultado = "Error en ActualizarRelevoTurnoOficiales: " + ex.Message + " / IdConsolidadoTurno: " + idConsolidadoTurno + " IdZona: " + idZona +
                            " Oficial: " + oficial + " Notas: " + notas;
            }

            return resultado;
        }

        public bool ActivarRelevoTurnoOficiales(long idConsolidadoTurno, string idZona)
        {
            bool resultado = false;
            string query = Turnos_Queries.ActivarRelevoTurnoOficiales;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@IdConsolidadoTurno", idConsolidadoTurno);
                        myCommand.Parameters.AddWithValue("@IdZona", idZona);

                        // Parámetro de salida
                        SqlParameter filasAfectadasParam = new SqlParameter("@FilasAfectadas", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        myCommand.Parameters.Add(filasAfectadasParam);

                        // Ejecutar el procedimiento almacenado
                        myCommand.ExecuteNonQuery();

                        // Obtener el valor del parámetro de salida
                        int filasAfectadas = (int)filasAfectadasParam.Value;
                        resultado = filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en ActivarRelevoTurnoOficiales: " + ex.Message);
            }

            return resultado;
        }

        public double ObtenerOEETurno(int idTurno)
        {
            double result = 0;
            string query = Turnos_Queries.ObtenerOEETurno;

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
                            result = table.Rows.Count > 0 && !table.Rows[0].IsNull("OEE") ? Convert.ToDouble(table.Rows[0]["OEE"]) : 0;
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
