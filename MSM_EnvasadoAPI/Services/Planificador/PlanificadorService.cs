using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Planificador;
using MSM_EnvasadoAPI.Mappers.Turnos;
using MSM_EnvasadoAPI.Models.Planificador;
using MSM_EnvasadoAPI.Models.Turnos;
using MSM_EnvasadoAPI.Queries.Planificador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ClosedXML.Excel;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.General;
using System.IO;
using Spire.Pdf;
using MSM_EnvasadoAPI.Mappers.General;

namespace MSM_EnvasadoAPI.Services.Planificador
{
    public class PlanificadorService : IPlanificadorService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;
        private double restoCantidadLimite = 0.8;

        public PlanificadorService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public void CargarWOPlanificadasJDE(string idPlanta, DateTime fechaInicio, DateTime fechaFin)
        {
            DataSet table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand("planificador.usp_Insert_WOPlanificadasJDE", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.CommandTimeout = 60;
                        myCommand.Parameters.AddWithValue("@IdPlanta",  idPlanta);
                        myCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                        myCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                        using (SqlDataAdapter da = new SqlDataAdapter())
                        {
                            da.SelectCommand = myCommand;
                            da.Fill(table);                           
                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public List<WOPlanificadasJDE_DTO> ObtenerWOPlanificadasJDE()
        {
            List<WOPlanificadasJDE_DTO> result = new List<WOPlanificadasJDE_DTO>();
            string query = Planificador_Queries.Obtener_WOPlanificadasJDE;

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
                            result = MapperPlanificador.MapearTablaListaPlanificadasDTO(table);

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

        public bool ActualizarEstadosWOPlanificadasJDE(List<int> ids, List<string> idsJDE, int nuevoEstado, string actualizadoPor)
        {
            string idsJDEStr = "'" + String.Join("','", idsJDE.ToArray()) + "'";
            string idsStr = String.Join(',', ids.ToArray());
            string query = Planificador_Queries.ActualizarEstado_WOPlanificadasJDE
                .Replace("#IDS#", (idsStr != "" ? idsStr: "0"))
                .Replace("#IDS_JDE#", (idsJDEStr != "" ? idsJDEStr : "''"))
                .Replace("#USER_UPDATE#", actualizadoPor ?? "PORTAL_MES");            

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@nuevoEstado", nuevoEstado);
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

        public void ProcesarWOSecuenciadasMES(DateTime fechaInicio, DateTime fechaFin)
        {

            string query = Planificador_Queries.Procesar_WOsManuales + " " + Planificador_Queries.Procesar_WOSecuenciadasMES;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.CommandTimeout = 60;
                        myCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                        myCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                        myCommand.ExecuteNonQuery();
                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<WOSecuenciadasMES_DTO> ObtenerWOSecuenciadasMES(DateTime fechaIni, DateTime fechaFin, string idLinea)
        {
            List<WOSecuenciadasMES_DTO> result = new List<WOSecuenciadasMES_DTO>();
            string query = Planificador_Queries.Obtener_WOSecuenciadasMES;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {

                        myCommand.Parameters.AddWithValue("@idLinea", idLinea != null ? idLinea : DBNull.Value);
                        myCommand.Parameters.AddWithValue("@fechaInicio", fechaIni);
                        myCommand.Parameters.AddWithValue("@fechaFin", fechaFin);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperPlanificador.MapearTablaListaSecuenciadasDTO(table);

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

        public bool InsertarWOSecuenciadasMES(List<WOSecuenciadasMES_DTO> dtos)
        {
            string insert = Planificador_Queries.Crear_WOSecuenciadasMES;

            foreach (WOSecuenciadasMES_DTO dto in dtos)
            {
                insert += Planificador_Queries.Post_Secuenciadas(dto);
            } 

            insert = insert.TrimEnd(',');
            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(insert, myCon))
                    {

                        int i = myCommand.ExecuteNonQuery();
                        if (i >= 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ActualizarWOSecuenciadasMES(List<WOSecuenciadasMES_DTO> dtos)
        {
            string update = string.Empty;

            foreach (WOSecuenciadasMES_DTO dto in dtos)
            {
                update += Planificador_Queries.Put_Secuenciadas(dto);
            }                

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(update, myCon))
                    {

                        int i = myCommand.ExecuteNonQuery();
                        if (i >= 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ActualizarIdMES_WOSecuenciadas(Dictionary<int, string> datos, string actualizadoPor)
        {
            string update = string.Empty;

            foreach (var kv in datos)
            {
                update += Planificador_Queries.ActualizarIdMES_WOSecuenciadas.Replace("#IDMES#", kv.Value).Replace("#ID#", kv.Key.ToString()).Replace("#USER_UPDATE#", actualizadoPor ?? "PORTAL_MES");
            }

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(update, myCon))
                    {

                        int i = myCommand.ExecuteNonQuery();
                        if (i >= 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool ActualizaFechaExportacion_WOSecuenciadas(List<int> ids)
        {
            string update = Planificador_Queries.ActualizarFechaExportacion_WOSecuenciadas.Replace("#IDS#", String.Join(',', ids.ToArray()));

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(update, myCon))
                    {

                        int i = myCommand.ExecuteNonQuery();
                        if (i >= 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool BorrarWOSecuenciadasMES(List<int> ids, string actualizadoPor)
        {

            try
            {
                string delete = Planificador_Queries.Borrar_WOSecuenciadasMES.Replace("#IDS#", String.Join(',', ids.ToArray())).Replace("USER_UPDATE", actualizadoPor ?? "PORTAL_MES");

                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(delete, myCon))
                    {
                        int i = myCommand.ExecuteNonQuery();
                        if (i >= 1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<ExportarWO_DTO> ExportarWO(DateTime fechaInicio, DateTime fechaFin, string lineas, out List<string> wosModificadas)
        {
            List<ExportarWO_DTO> result = new List<ExportarWO_DTO>();
            wosModificadas = new List<string>();

            // Antes de seleccionar las WOs a exportar, actualizamos los posibles cambios de estado con la query Procesar_WOSecuenciadasMES
            string query = Planificador_Queries.Procesar_WOSecuenciadasMES + " " + Planificador_Queries.Exportar_Planificacion;

            if (!String.IsNullOrEmpty(lineas))
            {
                query = query.Replace("#FILTRO_LINEAS#", "AND L.NumeroLinea in ("+lineas+")");
            }
            else
            {
                query = query.Replace("#FILTRO_LINEAS#", "");
            }

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {

                        myCommand.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                        myCommand.Parameters.AddWithValue("@fechaFin", fechaFin);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            // Primer select, lista de WOs que han cambiado de estado
                            while (myReader.Read())
                            {
                                wosModificadas.Add(myReader.GetString(myReader.GetOrdinal("IdMes")));
                            }

                            // Segundo select, con la lista de WOs a exportar
                            if (myReader.NextResult())
                            {
                                table.Load(myReader);
                                result = MapperPlanificador.MapearTablaListaExportarDTO(table);
                            }                            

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

        //public bool BorrarWOSecuenciadaMES(int id)
        //{
        //    string delete = Planificador_Queries.WOSecuenciadaMES_DELETE;

        //    try
        //    {

        //        using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
        //        {
        //            myCon.Open();

        //            using (SqlCommand myCommand = new SqlCommand(delete, myCon))
        //            {
        //                myCommand.Parameters.AddWithValue("@ID", id);
        //                int i = myCommand.ExecuteNonQuery();
        //                if (i >= 1)
        //                {
        //                    return true;
        //                }
        //                else
        //                {
        //                    return false;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        public List<Configuracion_DTO> ObtenerConfiguracion()
        {
            List<Configuracion_DTO> result = new();
            string query = Planificador_Queries.ObtenerConfiguracion;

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
                            result = MapperPlanificador.MapearTablaListaConfiguracionDTO(table);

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

        private Configuracion_DTO ObtenerConfiguracionPorId(int id)
        {
            List<Configuracion_DTO> result = new();
            string query = Planificador_Queries.ObtenerConfiguracionPorId;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@ID", id);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperPlanificador.MapearTablaListaConfiguracionDTO(table);

                            return result.FirstOrDefault();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Configuracion_DTO ActualizarConfiguracion(Configuracion_DTO dto)
        {

            string query = Planificador_Queries.ActualizarConfiguracion;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@ID", dto.Id);
                        myCommand.Parameters.AddWithValue("@VALOR", dto.Valor);

                        myCommand.ExecuteNonQuery();
                    }
                }

                return ObtenerConfiguracionPorId(dto.Id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<UltimasProducciones_DTO> ObtenerUltimasProduccionesLineas(DateTime fecha)
        {
            List<UltimasProducciones_DTO> result = new List<UltimasProducciones_DTO>();
            string query = Planificador_Queries.UltimasProduccionesLineas;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@FECHA", fecha);

                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {                            
                            table.Load(myReader);
                            result = MapperPlanificador.MapearTablaListaUltimasProduccionesDTO(table);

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

        public List<ClaveValorInfo_DTO> ObtenerProductosSIGI()
        {
            List<ClaveValorInfo_DTO> result = new List<ClaveValorInfo_DTO>();
            string query = Planificador_Queries.ProductosSIGI;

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
                            result = MapperPlanificador.MapearTablaListaProductosSIGIDTO(table);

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

        public InformePlanificacionExcel_DTO ObtenerInformePlanificacion(int semana, int anio, bool borrador)
        {
            var resultado = new InformePlanificacionExcel_DTO();

            //string query = Planificador_Queries.InformePlanificacionExcel;

            DataSet set = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    using (SqlCommand myCommand = new SqlCommand("planificador.usp_SELECT_InformePlanificacion", myCon))
                    {
                        myCommand.CommandType = CommandType.StoredProcedure;
                        myCommand.Parameters.AddWithValue("@Semana", semana);
                        myCommand.Parameters.AddWithValue("@Anio", anio);
                        myCommand.Parameters.AddWithValue("@Borrador", borrador);

                        using (SqlDataAdapter da = new SqlDataAdapter())
                        {
                            da.SelectCommand = myCommand;
                            da.Fill(set);

                            var datos = new List<InformePlanificacion_DTO>();
                            var turnos = new List<TurnosConBreak_DTO>();
                            var paramsLinea = new List<ParamsLinea_DTO>();
                            if (set.Tables.Count > 0)
                            {
                                datos = MapperPlanificador.MapearTablaListaInformePlanificacionDTO(set.Tables[0]);
                            }
                            if (set.Tables.Count > 1)
                            {
                                turnos = MapperTurnos.MapearTablaListaTurnosConBreakDTO(set.Tables[1]);
                            }
                            if (set.Tables.Count > 2)
                            {
                                paramsLinea = MapperGeneral.MapearTablaListaDTOParamsLinea(set.Tables[2]);
                            }

                            resultado.Datos = datos;
                            resultado.Turnos = turnos;
                            resultado.ParamsLinea = paramsLinea;

                            return resultado;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void GenerarInformePlanificacion(int semana, int anio, bool borrador, IGeneralService gService)
        {

            try
            {
                // Obtenemos los datos para el informe
                var informe = ObtenerInformePlanificacion(semana, anio, borrador);

                // Si no tenemos datos no generamos el excel
                if (informe.Datos.Count == 0)
                {
                    return;
                }

                // Nombre de los archivos
                var filesName = "Informe_Plan_SEM_" + semana.ToString() + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Ruta donde se guardaran los archivos
                // 5 ruta de informes instantaneos
                // 36 ruta borradores
                var ruta = new DirectoryInfo(gService.ObtenerEnlaceExterno( borrador ? 36 : 5 ));

                // Obtenemos los colores de las marcas para el excel
                var colores = gService.ObtenerExcelMarcaColor();

                // Generamos el Excel y lo guardamos en la ruta
                var excel = GenerarExcelInformePlanificacion(informe, semana, anio, colores);

                if (borrador)
                {
                    filesName = filesName.Replace("Informe", "Borrador");

                }
                var rutaExcel = Path.Combine(ruta.FullName, filesName + ".xlsx");
                excel.SaveAs(rutaExcel);

                return;

                // Generamos el pdf y lo guardamos en la ruta
                // Comentado al ser una librería de pago
                //using (MemoryStream memoryStream = new MemoryStream())
                //{
                //    excel.SaveAs(memoryStream);
                    
                //    var pdf = GenerarPdfInformePlanificacion(memoryStream);

                //    var rutaPdf = Path.Combine(ruta.FullName, filesName + ".pdf");
                    
                //    pdf.SaveToFile(rutaPdf, Spire.Xls.FileFormat.PDF);

                //    memoryStream.Close();
                //}               
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }        
        }

        private XLWorkbook GenerarExcelInformePlanificacion(InformePlanificacionExcel_DTO informe, int semana, int anio, List<Color_DTO> coloresMarcas)
        {
            var wbook = new XLWorkbook();
            DateTime fechaInicioSemana = Extensions.PrimerDiaSemana(anio, semana, System.Globalization.CultureInfo.CurrentCulture);
            DateTime fechaFinSemana = fechaInicioSemana.AddDays(6);

            GenerarHojaExcelInformePlanificacion(ref wbook, "Envases", TipoEnumTipoEnvase.ENVASE, informe, semana, fechaInicioSemana, fechaFinSemana);
            GenerarHojaExcelInformePlanificacion(ref wbook, "Cajas_Paquetes_Barriles", TipoEnumTipoEnvase.CAJA, informe, semana, fechaInicioSemana, fechaFinSemana);
            GenerarHojaExcelInformePlanificacion(ref wbook, "Pales", TipoEnumTipoEnvase.PALET, informe, semana, fechaInicioSemana, fechaFinSemana);
            GenerarHojaExcelInformePlanificacion(ref wbook, "HLS", TipoEnumTipoEnvase.HECTOLITROS, informe, semana, fechaInicioSemana, fechaFinSemana);
            GenerarHojaExcelEspecialInformePlanificacion(ref wbook, "HLS_2", TipoEnumTipoEnvase.HECTOLITROS, informe, semana, fechaInicioSemana, fechaFinSemana, coloresMarcas);
            GenerarHojaExcelResumenInformePlanificacion(ref wbook, "Resumen", informe, semana, fechaInicioSemana, fechaFinSemana);
            GenerarHojaExcelMarcasInformePlanificacion(ref wbook, "Marca_Semana", informe, semana, fechaInicioSemana, fechaFinSemana);

            return wbook;
        }

        private void GenerarHojaExcelInformePlanificacion(ref XLWorkbook wbook, string nombreHoja, TipoEnumTipoEnvase tipoEnvase, InformePlanificacionExcel_DTO informe, int semana, DateTime fechaIni, DateTime fechaFin)
        {
            var ws = wbook.Worksheets.Add(nombreHoja);

            // Cabecera Datos
            ws.Cell("B2").Value = "INFORME DE PLANIFICACIÓN SEMANAL - " + TipoEnumTipoEnvaseExtensions.GetNameForExcel(tipoEnvase).ToUpper();
            ws.Cell("B3").Value = "Semana";                 
            ws.Cell("F3").Value = semana;

            ws.Cell("B4").Value = "Fecha inicio";
            ws.Cell("F4").Value = fechaIni;
            ws.Cell("F4").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("B5").Value = "Fecha fin";
            ws.Cell("F5").Value = fechaFin;
            ws.Cell("F5").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("G3").Value = "Fecha Exportación: " + DateTime.Now.ToString("dd/MM/yyy HH:mm:ss");
            ws.Range("G3", "AI3").Merge();

            // Cabecera tabla
            ws.Cell("B8").Value = "Productos";
            ws.Range("B8", "F9").Merge();

            ws.Cell("G8").Value = "Cantidad de " + TipoEnumTipoEnvaseExtensions.GetNameForExcel(tipoEnvase);
            ws.Range("G8", "AI8").Merge();

            ws.Cell("B10").Value = "Línea";
            ws.Cell("C10").Value = "OEE Mx.Alc.";
            ws.Cell("D10").Value = "Marca";
            ws.Cell("E10").Value = "Artículo";
            ws.Cell("F10").Value = "Descripción";

            int f = 9;
            int c = 7;            
            for (int i = 0; i < 7; i++)
            {
                var diaActual = fechaIni.AddDays(i);
                ws.Cell(f, c).Value = diaActual;
                ws.Cell(f, c).Style.DateFormat.Format = "d-mmm.";
                ws.Range(f, c, f, c + 3).Merge();

                ws.Cell(f+1, c++).Value = "M";
                ws.Cell(f+1, c++).Value = "T";
                ws.Cell(f+1, c++).Value = "N";
                ws.Cell(f+1, c++).Value = "Tot";
            }
            ws.Cell("AI10").Value = "Tot Sem.";

            // Filas de datos
            var lineas = informe.Datos.OrderBy(o => o.IdLinea).Select(s => s.IdLinea).Distinct().ToList();

            var columnasTot = new List<string>()
                {
                    "J", "N", "R", "V", "Z", "AD", "AH"
                };

            f = 11;
            c = 2;
            var totalesLineaPos = new List<int>();
            //iteramos sobre las lineas
            foreach(var l in lineas)
            {
                var nombreLinea = l.Substring(l.LastIndexOf('.')+1);
                ws.Cell(f, c).Value = nombreLinea;

                var datosLinea = informe.Datos.Where(w => w.IdLinea.Equals(l));
                var marcas = datosLinea.OrderBy(o => o.Marca).Select(s => s.Marca).Distinct().ToList();
                var subtotalesPos = new List<int>();

                ws.Cell(f, c + 1).Value = OEEMaxAlc(datosLinea.ToList(),
                    informe.Turnos.Where(w => w.IdLinea == l).ToList(),
                    informe.ParamsLinea.Where(w => w.IdLinea == l).FirstOrDefault().VelocidadNominalLinea(l));
                ws.Cell(f, c + 1).Style.NumberFormat.Format = "0.00 %";

                // iteramos sobre las marcas
                foreach (var m in marcas)
                {
                    var productos = datosLinea.Where(s => s.Marca == m).OrderBy(o => o.IdProducto).ThenBy(o => o.FechaInicioPlanificada).ToList();

                    ws.Cell(f, c + 2).Value = m;
                    //iteramos sobre los productos
                    var subtotalesMarcaPos = new List<int>();
                    var wosProcesadas = new List<string>();
                    foreach (var p in productos)
                    {
                        ws.Cell(f, c + 3).Value = p.IdProducto;
                        ws.Cell(f, c + 4).Value = p.DescripcionProducto;
                        
                        double resto = 0.0;
                        //iteramos sobre los dias de la semana
                        for (int i = 0; i < 7; i++)
                        {
                            var diaActual = fechaIni.AddDays(i);
                            //turno M
                            var cellM = ws.Cell(f, c + 5 + (i * 4));
                            var cellMval = CantidadParaInformeExcel(p, informe.Turnos, diaActual, TipoEnumTipoTurno.MAÑANA, tipoEnvase, resto);
                            resto = cellMval.Item2;
                            if(cellMval.Item1 > 0)
                            {
                                cellM.Value = cellM.Value.IsNumber ? (int)cellM.Value + cellMval.Item1 : cellMval.Item1;
                            }                            
                            //turno T
                            var cellT = ws.Cell(f, c + 6 + (i * 4));
                            var cellTval = CantidadParaInformeExcel(p, informe.Turnos, diaActual, TipoEnumTipoTurno.TARDE, tipoEnvase, resto);
                            resto = cellTval.Item2;
                            if (cellTval.Item1 > 0)
                            {
                                cellT.Value = cellT.Value.IsNumber ? (int)cellT.Value + cellTval.Item1 : cellTval.Item1;
                            }                            
                            //turno N
                            var cellN = ws.Cell(f, c + 7 + (i * 4));
                            var cellNval = CantidadParaInformeExcel(p, informe.Turnos, diaActual, TipoEnumTipoTurno.NOCHE, tipoEnvase, resto);
                            resto = cellNval.Item2;
                            if (cellNval.Item1 > 0)
                            {
                                cellN.Value = cellN.Value.IsNumber ? (int)cellN.Value + cellNval.Item1 : cellNval.Item1;
                            }                            
                            // TOTAL
                            ws.Cell(f, c + 8 + (i * 4)).FormulaA1 = "SUM("+cellM.Address.ToString()+":"+ cellN.Address.ToString() + ")";
                        }

                        wosProcesadas.Add(p.Id);

                        if (!productos.Exists(e => !wosProcesadas.Contains(e.Id) && e.IdProducto == p.IdProducto))
                        {
                            // Total Semana
                            ws.Cell("AI" + f).FormulaA1 = $"SUM({String.Join(',', columnasTot.Select(s => $"{s}{f}"))})";
                            subtotalesMarcaPos.Add(f);
                            f++;
                        }                        
                    }
                    // Subtotal Marca
                    ws.Cell(f, c + 2).Value = "Subtotal " + m;
                    ws.Range(f, c + 2, f, c + 4).Merge();
                    ws.Range("D" + f, "AI" + f).Style.Fill.BackgroundColor = XLColor.FromHtml("#F2F2F2");
                    ws.Range("G" + f, "AI" + f).Style.Font.Bold = true;
                    subtotalesPos.Add(f);

                    if (subtotalesMarcaPos.Count == 0)
                    {
                        f++;
                        continue;
                    }

                    string fRango = "#C#" + subtotalesMarcaPos.First();
                    if (subtotalesMarcaPos.Count > 1)
                    {
                        fRango += ":#C#" + subtotalesMarcaPos.Last();
                    }

                    for(int j = 7; j <= 35; j++)
                    {
                        string actualRango = fRango.Replace("#C#", ws.Cell(f, j).Address.ColumnLetter);

                        ws.Cell(f, j).FormulaA1 = "SUM("+actualRango+")";                        
                    }

                    f++;
                }

                // Total linea
                ws.Cell(f, c).Value = "Total " + nombreLinea;
                ws.Range(f, c, f, c + 4).Merge();
                ws.Range("B" + f, "AI" + f).Style
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorderColor(XLColor.Black);
                totalesLineaPos.Add(f);

                if (subtotalesPos.Count == 0)
                {
                    f++;
                    continue;
                }

                string formulaRango = String.Join('+', subtotalesPos.Select(s => "#C#"+s));                

                for (int j = 7; j <= 35; j++)
                {
                    string actualFormula = formulaRango.Replace("#C#", ws.Cell(f, j).Address.ColumnLetter);

                    ws.Cell(f, j).FormulaA1 = actualFormula;
                }

                f++;
            }

            ws.Cell(f, c).Value = "Total Fábrica";
            ws.Range(f, c, f, c + 4).Merge();
            ws.Range("B" + f, "AI" + f).Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#B8CCE4"));

            if(totalesLineaPos.Count > 0)
            {
                string formula = String.Join('+', totalesLineaPos.Select(s => "#C#" + s));

                for (int j = 7; j <= 35; j++)
                {
                    string actualFormula = formula.Replace("#C#", ws.Cell(f, j).Address.ColumnLetter);

                    ws.Cell(f, j).FormulaA1 = actualFormula;
                }
            }
                        
            // Aplicamos estilos
            ws.Column("F").AdjustToContents();
            ws.Range("B2", "F5").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.White);
            ws.Cell("B8").Style
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Cell("G8").Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            ws.Cell("G3").Style
                .Font.SetBold(true)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range("B8", "AI10").Style
                .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                .Font.SetBold(true);
            ws.Range("G9", "AI9").Style
                .Font.SetBold(false)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range("B8", "B500").Style.Font.Bold = true;
            ws.Range("G11", "AI" + f).Style.NumberFormat.Format = "#,###";
            ws.Range("G10", "AI" + f).Difference(ws.Range(string.Join(';', columnasTot.Select(s => $"{s}10")))).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Column("C").Width = 10.5;

            //Bordes
            ws.Range("G8", "AI8").Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);            
            ws.Range("B10", "AH10").Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorderColor(XLColor.White)
                .Border.SetOutsideBorderColor(XLColor.White);
            ws.Range("B8", "AI10").Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            ws.Range("B8", "F"+f).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            ws.Range("B8", "AI" + f).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);

            // Bordes coolumnas turnos
            foreach (var ct in columnasTot)
            {
                ws.Column(ct).Width = 10;

                // Bordes columnas turnos
                ws.Range(ct + "9", ct + f).Style
                    .Border.SetRightBorder(XLBorderStyleValues.Thin)
                    .Border.SetRightBorderColor(XLColor.Black);
                ws.Range(ct + "10", ct + f).Style
                    .Border.SetLeftBorder(XLBorderStyleValues.Thin)
                    .Border.SetLeftBorderColor(XLColor.Black);
            }
            ws.Column("AI").Width = 10;
        }

        private void GenerarHojaExcelEspecialInformePlanificacion(ref XLWorkbook wbook, string nombreHoja, TipoEnumTipoEnvase tipoEnvase, InformePlanificacionExcel_DTO informe, int semana, DateTime fechaIni, DateTime fechaFin, List<Color_DTO> coloresMarcas)
        {
            var ws = wbook.Worksheets.Add(nombreHoja);

            // Cabecera Datos
            ws.Cell("B2").Value = "INFORME DE PLANIFICACIÓN SEMANAL - " + TipoEnumTipoEnvaseExtensions.GetNameForExcel(tipoEnvase).ToUpper() + "_2";
            ws.Cell("B3").Value = "Semana";
            ws.Cell("F3").Value = semana;
            ws.Range("F3", "G3").Merge();

            ws.Cell("B4").Value = "Fecha inicio";
            ws.Cell("F4").Value = fechaIni;
            ws.Cell("F4").Style.DateFormat.Format = "d-mmm.";
            ws.Range("F4", "G4").Merge();

            ws.Cell("B5").Value = "Fecha fin";
            ws.Cell("F5").Value = fechaFin;
            ws.Cell("F5").Style.DateFormat.Format = "d-mmm.";
            ws.Range("F5", "G5").Merge();

            ws.Cell("H3").Value = "Fecha Exportación: " + DateTime.Now.ToString("dd/MM/yyy HH:mm:ss");
            ws.Range("H3", "AG3").Merge();

            // Cabecera tabla
            ws.Cell("B8").Value = "Productos";
            ws.Range("B8", "C9").Merge();

            ws.Cell("E8").Value = "Cantidad de " + TipoEnumTipoEnvaseExtensions.GetNameForExcel(tipoEnvase);
            ws.Range("E8", "AG8").Merge();

            ws.Cell("B10").Value = "Línea";
            ws.Cell("C10").Value = "OEE Mx.Alc.";
            ws.Cell("D10").Value = "Turno";            

            int f = 9;
            int c = 5;
            for (int i = 0; i < 7; i++)
            {
                var diaActual = fechaIni.AddDays(i);
                ws.Cell(f, c).Value = diaActual;
                ws.Cell(f, c).Style.DateFormat.Format = "d-mmm.";
                ws.Range(f, c, f, c + 3).Merge();

                ws.Cell(f + 1, c++).Value = "Marca";
                ws.Cell(f + 1, c++).Value = "Artículo";
                ws.Cell(f + 1, c++).Value = "Descripción";
                ws.Cell(f + 1, c++).Value = "Tot";
            }
            ws.Cell("AG10").Value = "Tot Sem.";

            // Filas de datos
            var lineas = informe.Datos.OrderBy(o => o.IdLinea).Select(s => s.IdLinea).Distinct().ToList();

            var columnasTot = new List<string>()
                {
                    "H", "L", "P", "T", "X", "AB", "AF"
                };

            f = 11;
            c = 2;
            var totalesLineaPos = new List<int>();
            var resumenFinal = new List<Dictionary<string, int>>();

            //iteramos sobre las lineas
            foreach (var l in lineas)
            {
                var nombreLinea = l.Substring(l.LastIndexOf('.') + 1);
                ws.Cell(f, c).Value = nombreLinea;                

                var datosLinea = informe.Datos.Where(w => w.IdLinea.Equals(l)).OrderBy(o => o.FechaInicioPlanificada).ToList();

                ws.Cell(f, c + 1).Value = OEEMaxAlc(datosLinea, 
                    informe.Turnos.Where(w => w.IdLinea == l).ToList(), 
                    informe.ParamsLinea.Where(w => w.IdLinea == l).FirstOrDefault().VelocidadNominalLinea(l));
                ws.Cell(f, c + 1).Style.NumberFormat.Format = "0.00 %";

                var primeraFila = f;

                var filasTurnos = new List<(TipoEnumTipoTurno turno, int filas)>();
                var itFilas = new List<(string dia, TipoEnumTipoTurno turno, int it)>();

                // Bucle inicial sobre los 3 turnos de cada linea para saber cuantas filas tendrán (puede que haya más de 2 WOs en un turno y serán más de 2 filas, 
                // que son las mínimas de debe haber por turno)
                int filasAnt = 0;
                for (int i = 1; i < 4; i++)
                {
                    var turno = TipoEnumTipoTurnoExtensions.GetEnumById(i);
                    var wosTurno = WOsEnTurno(datosLinea, l, informe.Turnos, turno);
                    int numFilas = Math.Max(wosTurno.Count > 0 ? wosTurno.Max(m => m.Item2.Count) : 0, 2);

                    filasTurnos.Add((turno, numFilas));

                    // Nombre del turno
                    var turnoCell = ws.Cell(f + filasAnt, c + 2);
                    turnoCell.Value = turno.GetAbbreviation();
                    turnoCell.Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    ws.Range(f + filasAnt, c + 2, f + filasAnt + numFilas - 1, c + 2).Merge();

                    if (turno == TipoEnumTipoTurno.NOCHE)
                    {
                        ws.Range(f + filasAnt, c + 2, f + filasAnt + numFilas - 1, c + 2).Style
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorderColor(XLColor.Black);
                    }
                    filasAnt += numFilas;
                }

                ws.Rows(f, f + filasAnt + 1).Height = 38;

                foreach(var w in datosLinea) {
                    double resto = 0.0;
                    // Iteramos sobre los dias de la semana y los turnos para mostrar los datos de la wo donde corresponde.
                    for (int i = 0; i < 7; i++)
                    {
                        filasAnt = 0;
                        var diaActual = fechaIni.AddDays(i);

                        // Entrada en la tabla resumen, se crea aunque esté vacía para que haya siempre 1 diccionario por dia de la sem
                        if (resumenFinal.Count <= i)
                        {
                            resumenFinal.Add(new Dictionary<string, int>());
                        }

                        // Bucle de turnos
                        for (int j = 1; j < 4; j++)
                        {
                            var turno = TipoEnumTipoTurnoExtensions.GetEnumById(j);

                            var cellVal = CantidadParaInformeExcel(w, informe.Turnos, diaActual, turno, tipoEnvase, resto);
                            resto = cellVal.Item2;
                            if (cellVal.Item1 > 0)
                            {
                                // producción este turno;
                                var elemento = itFilas
                                    .FirstOrDefault(t => t.dia == diaActual.ToString("ddMMyyyy") && t.turno == turno);

                                if (elemento.Equals(default((string dia, TipoEnumTipoTurno turno, int it))))
                                {
                                    elemento = (diaActual.ToString("ddMMyyyy"), turno, 0);
                                    itFilas.Add(elemento);
                                }

                                int fAux = f + filasAnt + elemento.it;
                                int cAux = c + 3 + i * 4;

                                var cell = ws.Cell(fAux, cAux);
                                cell.Value = w.Marca;
                                cell.CellRight().Value = w.IdProducto;
                                cell.CellRight(2).Value = w.DescripcionProducto;
                                cell.CellRight(3).Value = cellVal.Item1;

                                int index = itFilas.IndexOf(elemento); 
                                itFilas[index] = (elemento.dia, elemento.turno, elemento.it + 1);

                                // Damos color al texto según la clase del producto
                                var color = coloresMarcas.Find(f => f.Descripcion.Equals(w.Marca));
                                if (color != null)
                                {
                                    ws.Range(fAux, cAux, fAux, cAux + 2).Style
                                        .Font.SetFontColor(XLColor.FromHtml("#" + color.Color));
                                }

                                // Guardamos los datos de la producción en el resumen
                                var classKey = w.Marca;
                                if (resumenFinal[i].TryGetValue(classKey, out var valorActual))
                                {
                                    resumenFinal[i][classKey] = valorActual + cellVal.Item1; // Actualizamos el valor existente
                                }
                                else
                                {
                                    resumenFinal[i][classKey] = cellVal.Item1; // Insertamos nuevo valor
                                }
                            }
                            filasAnt += filasTurnos.Find(f => f.turno == turno).filas;
                        }
                    }
                }

                f += filasTurnos.Sum(s => s.filas);

                // Totales linea
                ws.Cell(f, c).Value = "Total " + nombreLinea;
                ws.Range(f, c, f, c + 2).Merge();
                ws.Range("B" + f, "AG" + f).Style
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorderColor(XLColor.Black);
                totalesLineaPos.Add(f);

                foreach(var ct in columnasTot)
                {

                    ws.Cell(f, ct).FormulaA1 = $"SUM({ct}{primeraFila}:{ct}{f-1})";
                }

                // Total semana
                ws.Cell(f, "AG").FormulaA1 = $"SUM(E{f}:AF{f})";

                f++;
            }

            ws.Cell("B" + f).Value = "Total fábrica";

            string formulaRango = String.Join(',', totalesLineaPos.Select(s => $"#C#{s}"));

            foreach (var ct in columnasTot)
            {
                ws.Cell(f, ct).FormulaA1 = $"SUM({formulaRango.Replace("#C#", ct)})";
            }

            ws.Cell(f, "AG").FormulaA1 = $"SUM({formulaRango.Replace("#C#", "AG")})";

            // Aplicamos estilos

            //Cabecera
            ws.Range("B2", "F5").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.White);
            ws.Cell("H3").Style
                .Font.SetBold(true)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range("B8", "AG" + f).Style
               .Alignment.SetVertical(XLAlignmentVerticalValues.Center);            
            ws.Range("E8", "AG"+f).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);            
            ws.Range("B8", "AG10").Style
                .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                .Font.SetBold(true);
            ws.Range("B11", "AG"+f).Style
                .Font.SetBold(true);
            ws.Range("E9", "AG9").Style
                .Font.SetBold(false);
            ws.Range("B" + f, "AG" + f).Style
                .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"));
            ws.Range("AG11", "AG" + f).Style.NumberFormat.Format = "#,###";
            ws.Column("C").Width = 10.5;

            //Bordes
            ws.Range("E8", "AG8").Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            ws.Range("B10", "AF10").Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorderColor(XLColor.White)
                .Border.SetOutsideBorderColor(XLColor.White);
            ws.Range("B8", "AG10").Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            ws.Range("B8", "D" + f).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            ws.Range("B8", "AG" + f).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);

            foreach (var ct in columnasTot)
            {
                ws.Range(ct + "11", ct + f).Style.NumberFormat.Format = "#,###";
                ws.Column(ct).ColumnLeft().Width = 18;
                ws.Column(ct).ColumnLeft().Style.Alignment.WrapText = true;

                // Bordes columnas turnos
                ws.Range(ct + "9", ct + f).Style
                    .Border.SetRightBorder(XLBorderStyleValues.Thin)
                    .Border.SetRightBorderColor(XLColor.Black);
                ws.Range(ct + "10", ct + f).Style
                    .Border.SetLeftBorder(XLBorderStyleValues.Thin)
                    .Border.SetLeftBorderColor(XLColor.Black);
            }

            f += 4;
            // Tabla resumen inferior
            var brandsPosition = new Dictionary<string, int>();
            int d = 0;
            foreach(var r in resumenFinal)
            {
                foreach(var rf in r)
                {
                    if (!brandsPosition.ContainsKey(rf.Key))
                    {
                        brandsPosition.Add(rf.Key, brandsPosition.Count);                        
                    }

                    ws.Cell(f + brandsPosition[rf.Key], 5 + d * 4).Value = rf.Key;
                    ws.Cell(f + brandsPosition[rf.Key], 8 + d * 4).Value = rf.Value;
                }
                d++;
            }

            var fFinal = f + brandsPosition.Count - 1;

            foreach (var b in brandsPosition)
            {
                ws.Cell(f + b.Value, "AG").FormulaA1 = $"SUM({String.Join(',', columnasTot.Select(s => $"{s}{f + b.Value}"))})";
                ws.Cell(f + b.Value, "AH").Value = b.Key;
            }

            ws.Cell(f - 1, "AG").FormulaA1 = $"SUM(AG{f}:AG{fFinal})";
            ws.Cell(f - 1, "AG").Style
                .Font.SetBold(true);

            // Estilo resumen
            ws.Range("E"+f, "AH"+ fFinal).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            foreach (var ct in columnasTot)
            {
                ws.Range(ct + f, ct + fFinal).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
            }
            ws.Cell(f - 1, "AG").Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range("AG" + f, "AG" + fFinal).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorderColor(XLColor.Black);
        }

        private List<Tuple<string, List<InformePlanificacion_DTO>>> WOsEnTurno(List<InformePlanificacion_DTO> wos, string idLinea, List<TurnosConBreak_DTO> turnos, TipoEnumTipoTurno idTipoTurno)
        {
            var _turnos = turnos.Where(w => w.IdLinea.Equals(idLinea) && w.IdTipoTurno == TipoEnumTipoTurnoExtensions.GetId(idTipoTurno));

            //var result = new List<Tuple<string, List<InformePlanificacion_DTO>>>();

            var result = from turno in _turnos
            let tareasEnTurno = wos.Where(w => DuracionEnTurno(w, turno) > 0).ToList()
            where tareasEnTurno.Any()
            select new Tuple<string, List<InformePlanificacion_DTO>>(
                    turno.Fecha.ToString("dd/MM/yyyy"),
                    tareasEnTurno);


            return result.ToList();
        }

        private void GenerarHojaExcelResumenInformePlanificacion(ref XLWorkbook wbook, string nombreHoja, InformePlanificacionExcel_DTO informe, int semana, DateTime fechaIni, DateTime fechaFin)
        {
            var ws = wbook.Worksheets.Add(nombreHoja);

            // Cabecera Datos
            ws.Cell("B2").Value = "RESUMEN PLANIFICACIÓN SEMANAL";
            ws.Range("B2", "E2").Merge();
            ws.Cell("B3").Value = "Semana";
            ws.Cell("E3").Value = semana;

            ws.Cell("B4").Value = "Fecha inicio";
            ws.Cell("E4").Value = fechaIni;
            ws.Cell("E4").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("B5").Value = "Fecha fin";
            ws.Cell("E5").Value = fechaFin;
            ws.Cell("E5").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("F3").Value = "Fecha Exportación: " + DateTime.Now.ToString("dd/MM/yyy HH:mm:ss");
            ws.Range("F3", "L3").Merge();

            // Cabecera Tabla
            ws.Cell("B8").Value = "Número de WO";
            ws.Cell("C8").Value = "Artículo";
            ws.Cell("D8").Value = "Descripción";
            ws.Cell("E8").Value = "Línea";
            ws.Cell("F8").Value = "Fecha Inicio Planificada";
            ws.Cell("G8").Value = "Fecha Fin Planificada";
            ws.Cell("H8").Value = "Qty Envases";
            ws.Cell("I8").Value = "Qty Cajas/Paquetes/Barriles";
            ws.Cell("J8").Value = "Qty Palés";
            ws.Cell("K8").Value = "Qty HLS";
            ws.Cell("L8").Value = "Notas";

            // Iteramos sobre las líneas
            var lineas = informe.Datos.OrderBy(o => o.IdLinea).Select(s => s.IdLinea).Distinct().ToList();

            int f = 9;
            foreach (var l in lineas)
            {
                var nombreLinea = l.Substring(l.LastIndexOf('.') + 1);
                var wos = informe.Datos.Where(w => w.IdLinea.Equals(l)).OrderBy(o => o.FechaInicioPlanificada).ToList();

                
                foreach(var wo in wos)
                {
                    ws.Cell(f, 2).Value = wo.Id;
                    ws.Cell(f, 3).Value = wo.IdProducto;
                    ws.Cell(f, 4).Value = wo.DescripcionProducto;
                    ws.Cell(f, 5).Value = nombreLinea;
                    ws.Cell(f, 6).Value = wo.FechaInicioPlanificada.ToLocalTime();
                    ws.Cell(f, 6).Style.DateFormat.Format = "dd/mm/yyyy hh:mm:ss";
                    ws.Cell(f, 7).Value = wo.FechaFinPlanificada.ToLocalTime();
                    ws.Cell(f, 7).Style.DateFormat.Format = "dd/mm/yyyy hh:mm:ss";
                    ws.Cell(f, 8).Value = this.CantidadParaInformeExcel(wo, informe.Turnos, null, null, TipoEnumTipoEnvase.ENVASE, 0.0).Item1;
                    ws.Cell(f, 9).Value = this.CantidadParaInformeExcel(wo, informe.Turnos, null, null, TipoEnumTipoEnvase.CAJA, 0.0).Item1;
                    ws.Cell(f, 10).Value = this.CantidadParaInformeExcel(wo, informe.Turnos, null, null, TipoEnumTipoEnvase.PALET, 0.0).Item1;
                    ws.Cell(f, 11).Value = this.CantidadParaInformeExcel(wo, informe.Turnos, null, null, TipoEnumTipoEnvase.HECTOLITROS, 0.0).Item1;
                    ws.Cell(f, 12).Value = wo.Descripcion;

                    f++;
                }

                ws.Range(f, 2, f, 12).Style
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#E7EEF5"));
                f++;
            }

            f--;
            // Style
            ws.Column("B").AdjustToContents();
            ws.Column("D").AdjustToContents();
            ws.Column("F").AdjustToContents();
            ws.Column("G").AdjustToContents();
            ws.Column("H").AdjustToContents();
            ws.Column("I").AdjustToContents();

            ws.Range("B2", "E5").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.White);
            ws.Cell("F3").Style
                .Font.SetBold(true)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range("B8", "L8").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            ws.Range("B9", "L"+f).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            ws.Range("B9", "K" + f).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range("H9", "K" + f).Style.NumberFormat.Format = "#,###";
        }

        private void GenerarHojaExcelMarcasInformePlanificacion(ref XLWorkbook wbook, string nombreHoja, InformePlanificacionExcel_DTO informe, int semana, DateTime fechaIni, DateTime fechaFin)
        {
            var ws = wbook.Worksheets.Add(nombreHoja);

            // Cabecera Datos
            ws.Cell("B2").Value = "PLANIFICACIÓN SEMANAL POR MARCA";
            ws.Range("B2", "E2").Merge();
            ws.Cell("B3").Value = "Semana";
            ws.Cell("E3").Value = semana;

            ws.Cell("B4").Value = "Fecha inicio";
            ws.Cell("E4").Value = fechaIni;
            ws.Cell("E4").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("B5").Value = "Fecha fin";
            ws.Cell("E5").Value = fechaFin;
            ws.Cell("E5").Style.DateFormat.Format = "d-mmm.";

            ws.Cell("F3").Value = "Fecha Exportación: " + DateTime.Now.ToString("dd/MM/yyy HH:mm:ss");
            ws.Range("F3", "J3").Merge();

            // Cabecera Tabla
            ws.Cell("B8").Value = "Marcas";
            ws.Cell("C8").Value = "Qty Semanal Envases";
            ws.Cell("D8").Value = "Qty Sem Cajas/Barriles/Paquetes";
            ws.Cell("E8").Value = "Qty Semanal Palés";
            ws.Cell("F8").Value = "Qty Semanal Hls";

            // Iteramos sobre las marcas
            var marcas = informe.Datos.OrderBy(o => o.Marca).Select(s => s.Marca).Distinct().ToList();

            int f = 9;
            foreach (var m in marcas)
            {
                var datosMarca = informe.Datos.Where(w => w.Marca.Equals(m));

                ws.Cell(f, 2).Value = m;
                ws.Cell(f, 3).Value = datosMarca.Aggregate<InformePlanificacion_DTO, double>(0, (sum, val) => sum +
                    this.CantidadParaInformeExcel(val, informe.Turnos, null, null, TipoEnumTipoEnvase.ENVASE, 0.0).Item1);
                ws.Cell(f, 4).Value = datosMarca.Aggregate<InformePlanificacion_DTO, double>(0, (sum, val) => sum +
                    this.CantidadParaInformeExcel(val, informe.Turnos, null, null, TipoEnumTipoEnvase.CAJA, 0.0).Item1);
                ws.Cell(f, 5).Value = datosMarca.Aggregate<InformePlanificacion_DTO, double>(0, (sum, val) => sum +
                    this.CantidadParaInformeExcel(val, informe.Turnos, null, null, TipoEnumTipoEnvase.PALET, 0.0).Item1); 
                ws.Cell(f, 6).Value = datosMarca.Aggregate<InformePlanificacion_DTO, double>(0, (sum, val) => sum +
                    this.CantidadParaInformeExcel(val, informe.Turnos, null, null, TipoEnumTipoEnvase.HECTOLITROS, 0.0).Item1);
                
                f++;
            }
            ws.Range(f, 2, f, 6).Style
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#E7EEF5"));

            // Style
            ws.Column("C").AdjustToContents();
            ws.Column("D").AdjustToContents();
            ws.Column("E").AdjustToContents();
            ws.Column("F").AdjustToContents();
            ws.Column("G").AdjustToContents();

            ws.Range("B2", "E5").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.White);
            ws.Cell("F3").Style
                .Font.SetBold(true)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
            ws.Range("B8", "F8").Style
                .Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#DCE6F1"))
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            ws.Range("B9", "F" + f).Style
                .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            ws.Range("B8", "F" + f).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Range("C9", "F" + f).Style.NumberFormat.Format = "#,###";
        }

        private double OEEMaxAlc(List<InformePlanificacion_DTO> wos, List<TurnosConBreak_DTO> turnos, float VelocidadNominalLinea)
        {
            var envPlan = wos.Sum(el => {
                double total = 0;
                foreach (var t in turnos)
                {
                    total += DuracionEnTurno(el, t);
                }

                double prop = DuracionProporcional(el.FechaInicioPlanificada, el.FechaFinPlanificada, (int?)el.Duracion,
                    turnos.Select(s => new Tuple<DateTime, DateTime>(s.FechaInicio, s.FechaFin)).ToList());

                return el.Cantidad * prop * el.EnvasesPorPalet;
            });

            // Envases Teóricos
            var tiempoPlanificado = turnos.Sum(el => el.Duracion );

            var envTeo = tiempoPlanificado * VelocidadNominalLinea;
            double OEEPlan = 0.0;

            if (envTeo == 0)
            {
                OEEPlan = 0;
            }
            else
            {
                OEEPlan = envPlan / envTeo;
            }

            return OEEPlan;
        }

        private double DuracionProporcional(DateTime startR1, DateTime endR1, int? d1Minutes, List<Tuple<DateTime, DateTime>> rangos)
        {
            if (endR1 <= startR1)
                return 0.0;

            long duracionTotalInterseccionMin = 0;

            foreach(var r in rangos)
            {
                DateTime startR2 = r.Item1;
                DateTime endR2 = r.Item2;

                // Sin intersección
                if (endR1 <= startR2 || startR1 >= endR2)
                    continue;

                // Inicio/fin de la intersección
                var interseccionInicio = startR1 > startR2 ? startR1 : startR2;
                var interseccionFin = endR1 < endR2 ? endR1 : endR2;

                // Duración intersección (ms -> min, ceil)
                var duracionInterseccion = interseccionFin - interseccionInicio;
                if (duracionInterseccion <= TimeSpan.Zero) continue;

                long minutos = (long)Math.Ceiling(duracionInterseccion.TotalMinutes);
                duracionTotalInterseccionMin += Math.Max(minutos, 0);
            }

            // Duración total R1 en minutos (real si viene, o por fechas)
            long duracionTotalMin = d1Minutes.HasValue
                ? Math.Max(d1Minutes.Value, 0)
                : (long)Math.Ceiling((endR1 - startR1).TotalMinutes);

            if (duracionTotalMin <= 0) return 0.0;

            double porcentaje = (double)duracionTotalInterseccionMin / duracionTotalMin;

            // Opcional: clamp por seguridad numérica
            if (porcentaje < 0) porcentaje = 0;
            if (porcentaje > 1) porcentaje = 1;

            return porcentaje;
        }

        private double DuracionEnTurno(InformePlanificacion_DTO i, TurnosConBreak_DTO turno)
        {
            double duracionEnTurno = 0;

            if ((i.FechaInicioPlanificada >= turno.FechaInicio && i.FechaInicioPlanificada <= turno.FechaFin) ||
                        (i.FechaFinPlanificada >= turno.FechaInicio && i.FechaFinPlanificada <= turno.FechaFin) ||
                        (i.FechaInicioPlanificada < turno.FechaInicio && i.FechaFinPlanificada > turno.FechaFin))
            {
                // La WO tiene produccion este turno

                // Comprobamos posible break
                if (turno.FechaInicioBreak == null)
                {
                    duracionEnTurno = ((i.FechaFinPlanificada < turno.FechaFin ? i.FechaFinPlanificada : turno.FechaFin) -
                        (i.FechaInicioPlanificada > turno.FechaInicio ? i.FechaInicioPlanificada : turno.FechaInicio)).TotalHours;
                }
                else
                {
                    if (i.FechaInicioPlanificada < turno.FechaInicioBreak)
                    {
                        duracionEnTurno += ((i.FechaFinPlanificada < (DateTime)turno.FechaInicioBreak ? i.FechaFinPlanificada : (DateTime)turno.FechaInicioBreak) -
                        (i.FechaInicioPlanificada > turno.FechaInicio ? i.FechaInicioPlanificada : turno.FechaInicio)).TotalHours;
                    }
                    if (i.FechaFinPlanificada > turno.FechaFinBreak)
                    {
                        duracionEnTurno += ((i.FechaFinPlanificada < turno.FechaFin ? i.FechaFinPlanificada : turno.FechaFin) -
                        (i.FechaInicioPlanificada > (DateTime)turno.FechaFinBreak ? i.FechaInicioPlanificada : (DateTime)turno.FechaFinBreak)).TotalHours;
                    }
                }
            }

            return duracionEnTurno;
        }

        private ValueTuple<int, double> CantidadParaInformeExcel(InformePlanificacion_DTO i, List<TurnosConBreak_DTO> t, DateTime? fechaTurno, TipoEnumTipoTurno? idTipoTurno, TipoEnumTipoEnvase tipoEnvase, double resto)
        {
            var val = new ValueTuple<int, double>(0, resto);

            if (fechaTurno.HasValue && idTipoTurno.HasValue)
            {
                var turno = t.Where(w => w.IdLinea.Equals(i.IdLinea) && w.Fecha.Date == fechaTurno.Value.Date && w.IdTipoTurno == TipoEnumTipoTurnoExtensions.GetId(idTipoTurno.Value)).FirstOrDefault();
                if (turno != null)
                {
                    double duracionEnTurno = this.DuracionEnTurno(i, turno);

                    if (duracionEnTurno > 0)
                    {
                        // La WO tiene produccion este turno
                        var cantidadEnTurno = i.CantidadPorDuracion(duracionEnTurno);

                        // Añadimos los decimales que hayan quedado fuera del turno anterior para añadirlos a este                    
                        cantidadEnTurno += resto;

                        // Si la wo termina en este turno redondeamos el resultado para mostrar los posibles restos
                        if (i.FechaFinPlanificada <= turno.FechaFin)
                        {
                            var restoFinal = cantidadEnTurno - Math.Floor(cantidadEnTurno);
                            if (restoFinal >= restoCantidadLimite)
                            {
                                val.Item1 = (int)Math.Ceiling(cantidadEnTurno);
                            }
                            else
                            {
                                val.Item1 = (int)Math.Floor(cantidadEnTurno);
                            }
                            
                            val.Item2 = 0.0;
                        }
                        else
                        {
                            val.Item1 = (int)Math.Floor(cantidadEnTurno);
                            val.Item2 = cantidadEnTurno - val.Item1;
                        }
                    }
                }
            }
            else
            {
                // Comprobamos el tiempo que tiene la WO dentro de los turnos de la semana
                double duracionEnSemana= 0;

                foreach (var turno in t.Where(w => w.IdLinea.Equals(i.IdLinea)))
                {
                    duracionEnSemana += this.DuracionEnTurno(i, turno);
                }

                double cantidadSemana = i.CantidadPorDuracion(duracionEnSemana);

                var restoFinal = cantidadSemana - Math.Floor(cantidadSemana);
                if (restoFinal >= restoCantidadLimite)
                {
                    val.Item1 = (int)Math.Ceiling(cantidadSemana);
                }
                else
                {
                    val.Item1 = (int)Math.Floor(cantidadSemana);
                }

            }

            if (val.Item1 > 0)
            {
                switch (tipoEnvase)
                {
                    case TipoEnumTipoEnvase.ENVASE:
                        val.Item1 *= i.EnvasesPorPalet;
                        break;
                    case TipoEnumTipoEnvase.CAJA:
                        val.Item1 *= i.CajasPorPalet;
                        break;
                    case TipoEnumTipoEnvase.HECTOLITROS:
                        val.Item1 = (int)Math.Round(val.Item1 * i.EnvasesPorPalet * i.HectolitrosProducto);
                        break;
                }
            }            

            return val;
        }
    
        private Spire.Xls.Workbook GenerarPdfInformePlanificacion(MemoryStream stream)
        {
            Spire.Xls.Workbook doc = new Spire.Xls.Workbook();

            doc.LoadFromStream(stream);
            doc.ConverterSetting.SheetFitToWidth = true;

            return doc;
        }

        #region JustificacionesExportacion

        public List<JustificacionExportacion_DTO> ObtenerJustificacionesExportacion(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            List<JustificacionExportacion_DTO> result = new List<JustificacionExportacion_DTO>();
            string query = Planificador_Queries.JustificacionesExportacion_GET;

            DataTable table = new();

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();

                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@fechaDesde", fechaDesde != null ? fechaDesde : DBNull.Value);
                    myCommand.Parameters.AddWithValue("@fechaHasta", fechaHasta != null ? fechaHasta : DBNull.Value);

                    using (SqlDataReader myReader = myCommand.ExecuteReader())
                    {
                        table.Load(myReader);
                        result = MapperPlanificador.MapearTablaListaJustificacionExportacionDTO(table);

                        return result;
                    }
                }
            }
        }

        public void CrearJustificacionExportacion(JustificacionExportacion_DTO item)
        {
            string query = Planificador_Queries.JustificacionesExportacion_CREATE;

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();

                foreach(var linea in item.Lineas)
                {
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@Anio", item.Anio);
                        myCommand.Parameters.AddWithValue("@Semana", item.Semana);
                        myCommand.Parameters.AddWithValue("@Linea", linea);
                        myCommand.Parameters.AddWithValue("@IdMotivo", item.IdMotivo);
                        myCommand.Parameters.AddWithValue("@Comentario", item.Comentario);
                        myCommand.Parameters.AddWithValue("@Creado", item.Creado);

                        myCommand.ExecuteNonQuery();
                    }
                }                
            }
        }

        public void ActualizarJustificacionExportacion(JustificacionExportacion_DTO item)
        {
            string query = Planificador_Queries.JustificacionesExportacion_UPDATE;

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();

                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@IdJustificacion", item.IdJustificacion);
                    myCommand.Parameters.AddWithValue("@Anio", item.Anio);
                    myCommand.Parameters.AddWithValue("@Semana", item.Semana);
                    myCommand.Parameters.AddWithValue("@Linea", item.Linea);
                    myCommand.Parameters.AddWithValue("@IdMotivo", item.IdMotivo);
                    myCommand.Parameters.AddWithValue("@Comentario", item.Comentario);
                    myCommand.Parameters.AddWithValue("@Actualizado", item.Creado);

                    myCommand.ExecuteNonQuery();
                }
            }
        }

        public void EliminarJustificacionExportacion(int id)
        {
            string query = Planificador_Queries.JustificacionesExportacion_DELETE;

            using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
            {
                myCon.Open();

                using (SqlCommand myCommand = new SqlCommand(query, myCon))
                {
                    myCommand.Parameters.AddWithValue("@IdJustificacion", id);

                    myCommand.ExecuteNonQuery();
                }
            }
        }
        #endregion
    }
}
