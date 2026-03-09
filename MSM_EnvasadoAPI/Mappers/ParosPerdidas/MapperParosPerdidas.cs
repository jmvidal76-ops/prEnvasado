using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.ParosPerdidas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.ParosPerdidas
{
    public class MapperParosPerdidas
    {
        public static List<ParosPerdidasRelevoTurno_DTO> MapearParosPerdidasRelevoTurno(DataTable dt, bool porDuracion)
        {
            if (dt == null) throw new ArgumentNullException(nameof(dt));

            return dt.AsEnumerable()
            //----------------------------------------------
            // 1) Agrupamos por máquina
            //----------------------------------------------
            .GroupBy(r => r.Field<string>("MaquinaCausaNombre"))
            .Select(machineGroup => new ParosPerdidasRelevoTurno_DTO
            {
                Maquina = machineGroup.Key,
                PorDuracion = porDuracion,

                //------------------------------------------
                // 2) Dentro de la máquina, agrupamos por motivo
                //------------------------------------------
                Motivos = machineGroup
                    .GroupBy(r => new
                    {
                        Id = r.Field<int?>("MotivoId"),
                        Nombre = r.Field<string>("MotivoNombre")
                    })
                    .Select(motivoGroup => new ParosPerdidasRTGrupo_DTO
                    {
                        Id = motivoGroup.Key.Id.ToString(),
                        Nombre = motivoGroup.Key.Nombre,
                        PorDuracion = porDuracion,

                        //----------------------------------
                        // 3) Dentro del motivo, agrupamos por Equipo
                        //----------------------------------
                        SubGrupo = motivoGroup
                            .GroupBy(s1 => new
                            {
                                Id = s1.Field<string>("EquipoId"),
                                Nombre = s1.Field<string>("EquipoNombre")
                            })
                            .Select(equipoGroup => new ParosPerdidasRTGrupo_DTO {
                                Id = equipoGroup.Key.Id,
                                Nombre = equipoGroup.Key.Nombre,
                                PorDuracion = porDuracion,

                                //----------------------------------
                                // 4) Dentro del equipo, agrupamos por Descripcion
                                //----------------------------------
                                SubGrupo = equipoGroup
                                    .GroupBy(s1 => new
                                    {
                                        Id = s1.Field<string>("Descripcion"),
                                        Nombre = s1.Field<string>("Descripcion")
                                    })
                                    .Select(descripcionGroup => new ParosPerdidasRTGrupo_DTO
                                    {
                                        Id = descripcionGroup.Key.Id,
                                        Nombre = descripcionGroup.Key.Nombre,
                                        PorDuracion = porDuracion,

                                        //----------------------------------
                                        // 5) Dentro de la descripcion, tenemos la lista de paros
                                        //----------------------------------
                                        Paros = descripcionGroup.Select(r => new ParosRT_DTO
                                        {
                                            PorDuracion = porDuracion,
                                            // Si TipoParo llega como int:
                                            TipoParo = (TipoEnumTipoParo)r.Field<short>("IdTipoParoPerdida"),
                                            // …o si llega como string:
                                            //TipoParo = Enum.Parse<TipoEnumTipoParo>(r.Field<string>("TipoParo")),

                                            Valor = porDuracion ? r.Field<decimal>("Duracion") : r.Field<decimal>("NumParos"),
                                            Comentario = r.Field<string>("Descripcion")
                                        })
                                        .OrderByDescending(o => o.Valor)
                                        .ToList()
                                    })
                                    .OrderBy(o => o.Nombre)
                                    .ToList()
                            })
                            .OrderBy(o => o.Nombre)
                            .ToList()
                    })
                    .OrderBy(o => o.Nombre)
                    .ToList()
            })
            .ToList();
        }

        //public static List<ParosPerdidasRelevoTurno_DTO> MapearProduccionMaquinasDTO(DataSet ds, bool porDuracion)
        //{
        //    List<ParosPerdidasRTMotivos_DTO> motivos = new ();
        //    List<ParosPerdidasRelevoTurno_DTO> paros = new();

        //    if(ds.Tables.Count > 1)
        //    {
        //        motivos = MapearParosPerdidasRTMotivosDTO(ds.Tables[1]);
        //    }
        //    else
        //    {
        //        return paros;
        //    }

        //    foreach(DataRow r in ds.Tables[0].Rows)
        //    {
        //        ParosPerdidasRelevoTurno_DTO paro = new (){ 
        //            Maquina = r.Table.Columns.Contains("MAQUINA") ? r.Field<string>("MAQUINA") : "",
        //            PorDuracion = porDuracion
        //        };

        //        List<ParosPerdidasRTMotivos_DTO> motivosParo = new();
        //        foreach(var m in motivos)
        //        {
        //            string key = m.Id.ToString();
        //            motivosParo.Add(new ParosPerdidasRTMotivos_DTO
        //            {
        //                Id = m.Id,
        //                Nombre = m.Nombre,
        //                Valor = r.Table.Columns.Contains(key) && !r.IsNull(key) ? r.Field<decimal>(key) : 0,
        //            });
        //        }

        //        paro.Motivos = motivosParo;
        //        paro.Total = motivosParo.Select(e => e.Valor).Aggregate((a, b) => a + b);
        //        paros.Add(paro);
        //    }
            
        //    return paros;
        //}

        //public static List<ParosPerdidasRTMotivos_DTO> MapearParosPerdidasRTMotivosDTO(DataTable dt)
        //{
        //    return dt.AsEnumerable().Select(row =>
        //        new ParosPerdidasRTMotivos_DTO
        //        {
        //            Id = row.Table.Columns.Contains("MotivoId") ? row.Field<int>("MotivoId") : 0,
        //            Nombre = row.Table.Columns.Contains("MotivoNombre") ? row.Field<string>("MotivoNombre") : "",
        //        }
        //    ).ToList();
        //}
    }
}
