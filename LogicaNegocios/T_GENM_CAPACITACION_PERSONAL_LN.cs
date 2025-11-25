using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GENM_CAPACITACION_PERSONAL_LN
    {
        public Dictionary<string, object> prd_inserta_curso_personal(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_inserta_curso_personal(o_Personal);
        }

        /// <summary>
        ///MUESTRA SUS ULTIMAS CAPACITACIONES
        /// </summary>
        /// <param name="In_Trabajador"></param>
        /// <param name="NumPag"></param>
        /// <param name="CantRegxPag"></param>
        /// <returns></returns>
        public StringBuilder prd_pag_Last_capacitation(string In_Trabajador, int NumPag = 1, int CantRegxPag = 5)
        {
            StringBuilder LastCapacitacion = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();

            List<T_GENM_CAPACITACION_PERSONAL> l_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL_DA().prd_pagina_cursos_personal(In_Trabajador, NumPag, CantRegxPag);

            if (l_GENM_CAPACITACION_PERSONAL.Count()>0)
            {
                if (l_GENM_CAPACITACION_PERSONAL.First().TotalVirtual > CantRegxPag)
                {
                    t_head.Append("<div class='row'>");
                    t_head.Append("<div class='col-md-12 ' align='right'>");
                    t_head.Append("<span class='text-primary'>Última(s) " + CantRegxPag.ToString() + " capacitaciones</span>");
                    t_head.Append("</div>");
                    t_head.Append("</div>");
                }
                t_head.Append("<table class='table table-bordered table-condensed'>");
                foreach (T_GENM_CAPACITACION_PERSONAL item in l_GENM_CAPACITACION_PERSONAL )
                {
                    t_body.Append("<tr>");
                    t_body.Append("<td>");
                        t_body.Append("<div class='col-md-12'>");
                        t_body.Append("<span class='icon'><i title='Fecha de capacitación' class='fa fa-calendar'></i>&nbsp;Fecha </span> <div class='content'><span>:<b> " + item.DESC_ANIO + " - " + item.DESC_MES + "</b></span></div>");
                        t_body.Append("<span class='icon'><i title='Nombre del curso' class='fa fa-book'></i>&nbsp;Curso </span> <div class='content'><span>: " + item.DESC_CURSO + "</span></div>");
                        t_body.Append("<span class='icon'><i title='Grado de Instruccion' class='fa fa-gear'></i>&nbsp;Instrucción </span> <div class='content'><span>: " + item.DESC_ESFERA + "</span></div>");
                        t_body.Append("<span class='icon'><i title='Institución' class='fa fa-building-o'></i>&nbsp;Institución </span> <div class='content'><span>: " + item.DESC_INSTITUCION + "</span></div>");
                        t_body.Append("<span class='icon'><i title='Horas comprendidas' class='fa fa-clock-o'></i>&nbsp;Duración </span> <div class='content'><span>: " + item.HORAS_MINUTOS + " Hrs.</span></div>");
                        t_body.Append("</div>");
                    t_body.Append("</td>");
                    t_body.Append("</tr>");  
                }
                t_footer.Append("</table>");
                /*if (l_GENM_CAPACITACION_PERSONAL.First().TotalVirtual > CantRegxPag)
                {*/
                    t_footer.Append("<div class='' >");
                    t_footer.Append("<div class='col-md-12' align='center'>");
                    t_footer.Append("<a href='/Main/MisCursos' role='button' class='btn btn-sm btn-primary btn-block'><span class='fa fa-search'></span>&nbsp;Ver todas mis capacitaciones</a>");
                    t_footer.Append("</div>");
                    t_footer.Append("</div>");
                //}
                LastCapacitacion.Append(t_head.ToString());
                LastCapacitacion.Append(t_body.ToString());
                LastCapacitacion.Append(t_footer.ToString());
            }
            else
            {
                LastCapacitacion.Append("NO TIENES CAPACITACIONES");
            }

            return LastCapacitacion;
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_pagina_cursos_personal(string In_Trabajador, int NumPag = 1, int CantRegxPag = 5)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_pagina_cursos_personal(In_Trabajador, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_elimina_cursos(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_elimina_cursos(o_Personal);
        }

        public BEReporteCapacitacionPersonal prd_select_reporte_personal()
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_select_reporte_personal();
        }

        public StringBuilder rptPersonalDGAC(string Id_Nombre, string Id_Coordinacion_Tecnica, string Id_Anio, string Id_Mes, string Id_Curso, string Id_Esfera, string Id_Institucion, string Id_Pais)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();



            BEReporteCapacitacionPersonal T_Genm_Capacitacion_Personal = new T_GENM_CAPACITACION_PERSONAL_DA().prd_rpt_personal_dgac(Id_Nombre, Id_Coordinacion_Tecnica, Id_Anio, Id_Mes, Id_Curso, Id_Esfera, Id_Institucion, Id_Pais);

            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Inspecciones P.V.</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<img src='" + Variables.LogoMTC_xs + "' style='float:left'/>");
            strBodyBegin.Append("<br style='clear:both;'>");
            strBodyBegin.Append("<br>");

            strBodyBegin.Append("<h4 style='font-family: Calibri;text-align: center;'>");
            strBodyBegin.Append("LISTADO DEL PERSONAL DGAC");
            strBodyBegin.Append("</h4>");
            strBodyBegin.Append("<h5 style='font-family: Calibri;text-align: center;'>");
            strBodyBegin.Append("Fecha : " + Variables.FechaHoy.ToString("dd/mm/yyyy hh:mm tt"));
            strBodyBegin.Append("</h5>");

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");


            int totalrow = T_Genm_Capacitacion_Personal.l_T_Genm_Capacitacion_Personal.Count();

            if (totalrow == 0)
            {
                strTable.Append(strBodyBegin.ToString());

                strTable.Append("<table border='1' class='table-border' >");

                strTable.Append("<tbody>");

                strTable.Append("<tr>");
                strTable.Append("<td>");
                strTable.Append("<b>NO SE ENCONTRO NINGÚN REGISTRO</b>");
                strTable.Append("</td>");
                strTable.Append("</tr>");

                strTable.Append("</tbody>");

                strTable.Append("</table>");

                strTable.Append(strTableBody.ToString());
                strTable.Append(strTableFoot.ToString());




            }
            else
            {

                strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");

                strBodyBegin.Append("<div class='form-group'>");

                strBodyBegin.Append("<table border='1' class='table-border' style='width:2300px;'>");

                strBodyBegin.Append("<tr style='background-color: #337ab7; color:white'>");
                strBodyBegin.Append("<th style='text-align: center; width:370px;" + ";'>APELLIDOS Y NOMBRES</td>");
                strBodyBegin.Append("<th style='text-align: center; width:400px;" + ";'>COORDINACIÓN TÉCNICA</td>");
                strBodyBegin.Append("<th style='text-align: center; width:70px;" + ";'>AÑO</td>");
                strBodyBegin.Append("<th style='text-align: center; width:120px;" + ";'>MES</td>");
                strBodyBegin.Append("<th style='text-align: center; width:120px;" + ";'>INSTRUCCIÓN</td>");
                strBodyBegin.Append("<th style='text-align: center; width:650px;" + ";'>CURSO</td>");
                strBodyBegin.Append("<th style='text-align: center; width:60px;" + ";'>HH:MM</td>");
                strBodyBegin.Append("<th style='text-align: center; width:200px;" + ";'>INSTITUCIÓN</td>");
                strBodyBegin.Append("<th style='text-align: center; width:150px;" + ";'>PAÍS</td>");
                strBodyBegin.Append("<th style='text-align: center; width:150px;" + ";'>CIUDAD</td>");
                strBodyBegin.Append("</tr>");

                strTable.Append(strBodyBegin.ToString());

                foreach (T_GENM_CAPACITACION_PERSONAL obj in T_Genm_Capacitacion_Personal.l_T_Genm_Capacitacion_Personal)
                {
                    strTableBody.Append("<tr class='tr_hover'>");
                    strTableBody.Append("<td style='background-color:#F5F2C2;' class='text-left'>" + obj.NOMBRE_PERSONAL.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CT.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_ANIO.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_MES.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_ESFERA.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CURSO.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + (obj.HORAS.ToString() + ":" + obj.MINUTOS.ToString().PadLeft(2, '0')).ToString() + "<span style='color:white;'>.</span></td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_INSTITUCION.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_PAIS.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CIUDAD.ToString() + "</td>");
                    strTableBody.Append("</tr>");

                }

                strTable.Append(strTableBody.ToString());

                strTable.Append("</table>");
                strTable.Append("</div>");

                strTable.Append("</div>");

                strTable.Append(strBodyEnd.ToString());

            }



            return strTable;
        }

        public StringBuilder rptPersonalDGACExport(string Id_Nombre, string Id_Coordinacion_Tecnica, string Id_Anio, string Id_Mes, string Id_Curso, string Id_Esfera, string Id_Institucion, string Id_Pais)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();



            BEReporteCapacitacionPersonal T_Genm_Capacitacion_Personal = new T_GENM_CAPACITACION_PERSONAL_DA().prd_rpt_personal_dgac(Id_Nombre, Id_Coordinacion_Tecnica, Id_Anio, Id_Mes, Id_Curso, Id_Esfera, Id_Institucion, Id_Pais);

            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Inspecciones P.V.</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<img src='" + Variables.LogoMTC_xs + "' style='float:left'/>");
            strBodyBegin.Append("<br style='clear:both;'>");
            strBodyBegin.Append("<br>");

            strBodyBegin.Append("<h4 style='font-family: Calibri;text-align: center;'>");
            strBodyBegin.Append("LISTADO DEL PERSONAL DGAC");
            strBodyBegin.Append("</h4>");
            strBodyBegin.Append("<h5 style='font-family: Calibri;text-align: center;'>");
            strBodyBegin.Append("Fecha : " + Variables.FechaHoy.ToString("dd/mm/yyyy hh:mm tt"));
            strBodyBegin.Append("</h5>");

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");


            int totalrow = T_Genm_Capacitacion_Personal.l_T_Genm_Capacitacion_Personal.Count();

            if (totalrow == 0)
            {
                strTable.Append(strBodyBegin.ToString());

                strTable.Append("<table border='1' class='table-border ' >");

                strTable.Append("<tbody>");

                strTable.Append("<tr>");
                strTable.Append("<td>");
                strTable.Append("<b>NO SE ENCONTRO NINGÚN REGISTRO</b>");
                strTable.Append("</td>");
                strTable.Append("</tr>");

                strTable.Append("</tbody>");

                strTable.Append("</table>");

                strTable.Append(strTableBody.ToString());
                strTable.Append(strTableFoot.ToString());




            }
            else
            {

                strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");

                strBodyBegin.Append("<div class='form-group'>");

                strBodyBegin.Append("<table border='1' class='table-border TableFormat' style='width:850px;'>");

                strBodyBegin.Append("<tr style='background-color: #337ab7; color:white'>");
                strBodyBegin.Append("<th style='text-align: center; width:400px;" + ";'>APELLIDOS Y NOMBRES</td>");
                strBodyBegin.Append("<th style='text-align: center; width:400px;" + ";'>COORDINACIÓN TÉCNICA</td>");
                strBodyBegin.Append("<th style='text-align: center; width:70px;" + ";'>AÑO</td>");
                strBodyBegin.Append("<th style='text-align: center; width:120px;" + ";'>MES</td>");
                strBodyBegin.Append("<th style='text-align: center; width:120px;" + ";'>INSTRUCCIÓN</td>");
                strBodyBegin.Append("<th style='text-align: center; width:650px;" + ";'>CURSO</td>");
                strBodyBegin.Append("<th style='text-align: center; width:60px;" + ";'>HH:MM</td>");
                strBodyBegin.Append("<th style='text-align: center; width:170px;" + ";'>INSTITUCIÓN</td>");
                strBodyBegin.Append("<th style='text-align: center; width:150px;" + ";'>PAIS</td>");
                strBodyBegin.Append("<th style='text-align: center; width:150px;" + ";'>CIUDAD</td>");
                strBodyBegin.Append("</tr>");

                strTable.Append(strBodyBegin.ToString());

                foreach (T_GENM_CAPACITACION_PERSONAL obj in T_Genm_Capacitacion_Personal.l_T_Genm_Capacitacion_Personal)
                {
                    strTableBody.Append("<tr class='tr_hover'>");
                    strTableBody.Append("<td style='background-color:#F5F2C2;' class='text-left'>" + obj.NOMBRE_PERSONAL.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CT.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_ANIO.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_MES.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_ESFERA.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CURSO.ToString() + "</td>");
                    strTableBody.Append("<td style='text-align: right;'>" + (obj.HORAS.ToString() + ":" + obj.MINUTOS.ToString().PadLeft(2, '0')).ToString() + "<span style='color:white;'>.</span></td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_INSTITUCION.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_PAIS.ToString() + "</td>");
                    strTableBody.Append("<td class='text-left'>" + obj.DESC_CIUDAD.ToString() + "</td>");
                    strTableBody.Append("</tr>");

                }

                strTable.Append(strTableBody.ToString());

                strTable.Append("</table>");
                strTable.Append("</div>");

                strTable.Append("</div>");

                strTable.Append(strBodyEnd.ToString());

            }



            return strTable;
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_lista_cursos_personal(string In_Trabajador)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_lista_cursos_personal(In_Trabajador);
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_detalle_personal(string Index)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_detalle_personal(Index);
        }

        public Dictionary<string, object> prd_update_curso_personal(T_GENM_CAPACITACION_PERSONAL o_Personal)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_update_curso_personal(o_Personal);
        }

        public Dictionary<string, object> PRD_INSERT_CATEGORIA_CURSOS(T_GENM_CAPACITACION_PERSONAL obj_CAPACITACION, XElement xEleCapacitacion, XElement xEleEspecialidad)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_INSERT_CATEGORIA_CURSOS(obj_CAPACITACION, xEleCapacitacion, xEleEspecialidad);
        }

        public List<T_GENM_CAPACITACION_PERSONAL> prd_lista_BAndeja_cursos_personal(string In_Trabajador)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().prd_lista_BAndeja_cursos_personal(In_Trabajador);
        }

        public List<T_GENM_CAPACITACION_PERSONAL> PRD_LISTA_CURSOS_CATEGORIZADOS_PERSONAL(string XID_TRABAJADOR, string XID_CATEGORIA_CAPACITACION)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_LISTA_CURSOS_CATEGORIZADOS_PERSONAL(XID_TRABAJADOR, XID_CATEGORIA_CAPACITACION);
        }
        public Dictionary<string, object> PRD_UNSELECT_CATEGORIA_CURSOS(T_GENM_HCAPACITACION_PERSONAL obj_HCAPACITACION, XElement xEleCapacitacion)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_UNSELECT_CATEGORIA_CURSOS(obj_HCAPACITACION, xEleCapacitacion);
        }

        public T_GENM_CAPACITACION_PERSONAL PRD_MSELECT_CURSO_CAPACITACION(string XID_CAPACITACION_PERSONAL)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_MSELECT_CURSO_CAPACITACION(XID_CAPACITACION_PERSONAL);
        }

        public StringBuilder rptControlCapacitacionDGAC(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            

            T_GEND_DIRECCION_COORDINACION o_DireccionCoordinacion = new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_SELECT_CONTROL_CAPACITACION(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA);

            int tamanio_table = 350 + o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 * 120;

            strTable.Append("<div class='panel'>");
                    strTable.Append("<div class='col-md-12' align='left'>");
                        strTable.Append("<img style='width:200px;' src="+Variables.LogoMTC_xs+" alt='imagen_institucional' />");
                        strTable.Append("<br/>");
                        strTable.Append("<br/>");
                        strTable.Append("<br/>");
                        strTable.Append("<br/>");
                    strTable.Append("</div>");
                
            strTable.Append("</div>");

            if(o_DireccionCoordinacion.l_GENM_TRABAJADOR.Count>0)
            {
                strTable.Append("<div class='col-md-12'>");
                strTableHeader.Append("<table width='"+tamanio_table.ToString()+"px;' border='1' class='table_content'>");
                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td></td>");
                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    strTableHeader.Append("<td align='center' class='text-center tr_header' colspan=" + o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 + ">Cursos de especialidad</td>");
                }
                strTableHeader.Append("</tr>");

                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td class='text-center tr_header' style='height:100px;'>NOMNBRE</td>");
                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p=>p.NOMBRE_ESPECIALIDAD))
                    {
                        strTableHeader.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.NOMBRE_ESPECIALIDAD + "</td>");  
                    } 
                }
                strTableHeader.Append("</tr>");

                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td class='text-center tr_header'>" + o_DireccionCoordinacion.l_GENM_TRABAJADOR.First().COORDINACION_TECNICA.ToString() + "</td>");

                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                    {
                        strTableHeader.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.STR_FRECUENCIA + "</td>");
                    }
                }

                strTableHeader.Append("</tr>");

                foreach (var trabajador in o_DireccionCoordinacion.l_GENM_TRABAJADOR)
                {
                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td class='td_nombre' style='width:350px;'>");
                    strTableBody.Append(trabajador.FULLNAME_PERSONA_NATURAL);
                    strTableBody.Append("</td>");

                    if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                    {
                        //Calculamos las fechas de los trabajadores

                        List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Especialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(trabajador.XID_TRABAJADOR);

                        foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                        {
                            List<T_GEND_PROGRAMA_ESPECIALIDAD> new_especialidad = l_Especialidad.Where(p => p.ID_DPROGRAMA_ESPECIALIDAD == Especialidad.ID_DPROGRAMA_ESPECIALIDAD).ToList();
                            
                            //if (l_Especialidad.Where(p => p.ID_DPROGRAMA_ESPECIALIDAD == Especialidad.ID_DPROGRAMA_ESPECIALIDAD).Count()>0)
                            //{

                                if (new_especialidad.First().FLG_REQUISITO)
                                {
                                    //Fecha
                                    strTableBody.Append("<td class='text-center tr_select' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                    //Curso
                                    strTableBody.Append("<td style='width:120px;' class='tr_select'>");
                                    strTableBody.Append("<div align='center'>");
                                    if (new_especialidad.First().ID_CAPACITACION_PERSONAL != 0)
                                        strTableBody.Append("<a class='btn btn-primary btn-xs' onclick=ViewLastCap('" + new_especialidad.First().XID_CAPACITACION_PERSONAL + "') data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>");
                                    if (new_especialidad.First().SEMAFORO != "White")
                                        strTableBody.Append("&nbsp;<span class='badge' style='background-color:" + new_especialidad.First().SEMAFORO + "'>&nbsp;&nbsp;</span></div>");
                                    strTableBody.Append("</div>");

                                    strTableBody.Append("</td>");
                                }
                                else
                                {
                                    //Fecha
                                    strTableBody.Append("<td class='text-center' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                    //Curso
                                    strTableBody.Append("<td style='width:120px;'>");
                                    strTableBody.Append("<div align='center'>");
                                    if (new_especialidad.First().ID_CAPACITACION_PERSONAL != 0)
                                        strTableBody.Append("<a class='btn btn-primary btn-xs' onclick=ViewLastCap('" + new_especialidad.First().XID_CAPACITACION_PERSONAL + "') data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>");
                                    if (new_especialidad.First().SEMAFORO != "White")
                                        strTableBody.Append("&nbsp;<span class='badge' style='background-color:" + new_especialidad.First().SEMAFORO + "'>&nbsp;&nbsp;</span></div>");
                                    strTableBody.Append("</div>");

                                    strTableBody.Append("</td>");
                                }

                                

                            //}
                            /*else
                            {
                                //Fecha
                                strTableBody.Append("<td style='width:120px;'></td>");
                                //Curso
                                strTableBody.Append("<td style='width:120px;'></td>");
                            }
                            */
                            
                        }
                    }

                    strTableBody.Append("</tr>");    
                }
                strTableHeader.Append(strTableBody.ToString());
                strTableHeader.Append("</table>");
            }
            else{
                strTable.Append("<div class='col-md-12'>");
                strTable.Append("<div class='alert alert-info'>");
                strTable.Append("<p>NO EXISTE TRABAJADORES ASOCIADOS A LA DIRECCIÓN Y/O COORDINACIÓN</p>");
                strTable.Append("</div>");    
                strTable.Append("</div>");    
            }

            strTable.Append(strTableHeader.ToString());
            
            strTable.Append("</div>");

            return strTable;
        }

        public StringBuilder rptControlCapacitacionDGAC2(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();



            T_GEND_DIRECCION_COORDINACION o_DireccionCoordinacion = new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_SELECT_CONTROL_CAPACITACION(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA);

            int tamanio_table = 350 + o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 * 120;

            strTable.Append("<div class='panel'>");
            strTable.Append("<div class='col-md-12' align='left'>");
            strTable.Append("<img style='width:200px;' src=" + Variables.LogoMTC_xs + " alt='imagen_institucional' />");
            strTable.Append("<br/>");
            strTable.Append("<br/>");
            strTable.Append("<br/>");
            strTable.Append("<br/>");
            strTable.Append("</div>");

            strTable.Append("</div>");

            if (o_DireccionCoordinacion.l_GENM_TRABAJADOR.Count > 0)
            {
                strTable.Append("<div class='col-md-12'>");
                strTableHeader.Append("<table width='" + tamanio_table.ToString() + "px;' border='1' class='table_content'>");
                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td></td>");
                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    strTableHeader.Append("<td align='center' class='text-center tr_header' colspan=" + o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 + ">Cursos de especialidad</td>");
                }
                strTableHeader.Append("</tr>");

                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td class='text-center tr_header' style='height:100px;'>NOMNBRE</td>");
                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                    {
                        strTableHeader.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.NOMBRE_ESPECIALIDAD + "</td>");
                    }
                }
                strTableHeader.Append("</tr>");

                strTableHeader.Append("<tr>");
                strTableHeader.Append("<td class='text-center tr_header'>" + o_DireccionCoordinacion.l_GENM_TRABAJADOR.First().COORDINACION_TECNICA.ToString() + "</td>");

                if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                {
                    foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                    {
                        strTableHeader.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.STR_FRECUENCIA + "</td>");
                    }
                }

                strTableHeader.Append("</tr>");

                foreach (var trabajador in o_DireccionCoordinacion.l_GENM_TRABAJADOR)
                {
                    strTableBody.Append("<tr>");
                    strTableBody.Append("<td class='td_nombre' style='width:350px;'>");
                    strTableBody.Append(trabajador.FULLNAME_PERSONA_NATURAL);
                    strTableBody.Append("</td>");

                    if (o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                    {
                        //Calculamos las fechas de los trabajadores

                        List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Especialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(trabajador.XID_TRABAJADOR);

                        foreach (var Especialidad in o_DireccionCoordinacion.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                        {
                            List<T_GEND_PROGRAMA_ESPECIALIDAD> new_especialidad = l_Especialidad.Where(p => p.ID_DPROGRAMA_ESPECIALIDAD == Especialidad.ID_DPROGRAMA_ESPECIALIDAD).ToList();

                            //if (l_Especialidad.Where(p => p.ID_DPROGRAMA_ESPECIALIDAD == Especialidad.ID_DPROGRAMA_ESPECIALIDAD).Count()>0)
                            //{

                            if (new_especialidad.First().FLG_REQUISITO)
                            {
                                //Fecha
                                strTableBody.Append("<td class='text-center tr_select' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                //Curso
                                strTableBody.Append("<td style='width:120px;' class='tr_select'>");
                                strTableBody.Append("<div align='center'>");
                                
                                if (new_especialidad.First().SEMAFORO != "White")
                                    strTableBody.Append("&nbsp;<span style='color:" + new_especialidad.First().SEMAFORO + "'><b><u>estado</u></b></span></div>");
                                strTableBody.Append("</div>");

                                strTableBody.Append("</td>");
                            }
                            else
                            {
                                //Fecha
                                strTableBody.Append("<td class='text-center' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                //Curso
                                strTableBody.Append("<td style='width:120px;'>");
                                strTableBody.Append("<div align='center'>");

                                if (new_especialidad.First().SEMAFORO != "White")
                                    strTableBody.Append("&nbsp;<span style='color:" + new_especialidad.First().SEMAFORO + "'><b><u>estado</u></b></span></div>");
                                strTableBody.Append("</div>");

                                strTableBody.Append("</td>");
                            }



                            //}
                            /*else
                            {
                                //Fecha
                                strTableBody.Append("<td style='width:120px;'></td>");
                                //Curso
                                strTableBody.Append("<td style='width:120px;'></td>");
                            }
                            */

                        }
                    }

                    strTableBody.Append("</tr>");
                }
                strTableHeader.Append(strTableBody.ToString());
                strTableHeader.Append("</table>");
            }
            else
            {
                strTable.Append("<div class='col-md-12'>");
                strTable.Append("<div class='alert alert-info'>");
                strTable.Append("<p>NO EXISTE TRABAJADORES ASOCIADOS A LA DIRECCIÓN Y/O COORDINACIÓN</p>");
                strTable.Append("</div>");
                strTable.Append("</div>");
            }

            strTable.Append(strTableHeader.ToString());

            strTable.Append("</div>");

            return strTable;
        }

        public Dictionary<string, object> PRD_INSERTA_FILE (T_GENM_CAPACITACION_FILE obj_CapacitacionFile)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_INSERTA_FILE(obj_CapacitacionFile);
        }

        public T_GENM_CAPACITACION_FILE PRD_DETALLE_CAP_DIGITAL(string XID_CAPACITACION_FILE)
        {
            return new T_GENM_CAPACITACION_PERSONAL_DA().PRD_DETALLE_CAP_DIGITAL(XID_CAPACITACION_FILE);
        }


        /// <summary>
        /// Reporte Consolidado de Capacitaciones y Especializaciones (Visualizacion)
        /// </summary>
        /// <param name="XID_DIRECCION_MTC"></param>
        /// <param name="XID_COORDINACION_TECNICA"></param>
        /// <returns></returns>
        public StringBuilder ConsolidadoCapacitacionEspecializacion(string XID_DIRECCION_MTC_RRHH, string XID_COORDINACION_TECNICA_RRHH)
        {
            StringBuilder strLeyenda = new StringBuilder();

            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableGroupExtranjero = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();


            //Obtenemos las Areas y los trabajadores
            T_GEND_DIRECCION_COORDINACION o_DireccionCoordinacion = new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_CONSOLIDADO_CAPACITACION(XID_DIRECCION_MTC_RRHH, XID_COORDINACION_TECNICA_RRHH);

            int cont_area = 0;

            if(o_DireccionCoordinacion.l_GEND_DIRECCION_COORDINACION.Count()>0)
            {
                //INICIO LEYENDA
                strLeyenda.Append("<p>");
                strLeyenda.Append("<a class='btn btn-default collapsed' data-toggle='collapse' href='#collapseExample' role='button' aria-expanded='false' aria-controls='collapseExample'>");
                strLeyenda.Append("<span class='fa fa-eye'></span> &nbsp; Ver Leyenda");
                strLeyenda.Append("</a>");
                strLeyenda.Append("</p>");

                strLeyenda.Append("<div class='panel panel-body collapse' id='collapseExample' aria-expanded='false' style='height: 32px;'>");
                strLeyenda.Append("<div class='card card-body'>");
                strLeyenda.Append("<p><span style='background-color:#d3e0e9;'>[Nombre Categoría / Especialidad]</span>  : Categoría / Especialidad Obligatoria </p>");
                strLeyenda.Append("<p><span class='fa fa-tachometer'></span>&nbsp;<span class='badge' style='background-color:#95cd95'>&nbsp;&nbsp;</span> : Categoría / Especialidad Conforme</p>");
                strLeyenda.Append("<p><span class='fa fa-tachometer'></span>&nbsp;<span class='badge' style='background-color:#ee9851'>&nbsp;&nbsp;</span> : Categoría / Especialidad próxima a vencer (dentro de " + ((int)EnumNotificacionCurso.PLAZO_NOTIFICACION).ToString() + " meses)</p>");
                strLeyenda.Append("<p><span class='fa fa-tachometer'></span>&nbsp;<span class='badge' style='background-color:#ec3f51'>&nbsp;&nbsp;</span> : Categoría / Especialidad Vencida</p>");
                strLeyenda.Append("</div>");
                strLeyenda.Append("</div>");
                //FIN LEYENDA

                strTable.Append(strLeyenda.ToString());

                foreach (T_GEND_DIRECCION_COORDINACION item in o_DireccionCoordinacion.l_GEND_DIRECCION_COORDINACION)
                {

                    cont_area++;
                    strTable.Append("<div class='row'>");

                    strTable.Append("<div class='col-md-12'>");
                    strTable.Append("<div class='panel-border' style='padding-bottom:0px;'>");
                    strTable.Append("<div class='row panel panel-simple'>");
                    strTable.Append("<div class='panel-heading' style='padding:15px 15px; background-color:#F4F4F4;'>");
                    
                    strTable.Append("<span style='font-size:15px;'>");
                    strTable.Append("<i class='fa fa-users fa-2x'></i>&nbsp;INSPECTORES DE LA "+DataUtil.NullString(item.DES_COORDINACION));
                    strTable.Append("</span>");

                    strTable.Append("<div class='ibox-tools'>");
                    strTable.Append("<a data-toggle='collapse' href='#" + cont_area.ToString() + "' role='button' aria-expanded='false' aria-controls='" + cont_area.ToString() + "'>");
                    strTable.Append("<i class='fa fa-chevron-down'></i>");
                    strTable.Append("</a>");
                    strTable.Append("</div>");

                    strTable.Append("</div>");
                    strTable.Append("<div class='panel-body collapse' id='" + cont_area.ToString() + "'>");

                    //Inicio BODY

                    T_GEND_DIRECCION_COORDINACION o_Cursos_Especialidad = new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_CONSOLIDADO_CURSOS_ESPECIALIDAD(item.XID_DIRECCION_MTC, item.XID_COORDINACION_TECNICA);

                    int tamanio_table = 350 + o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 * 120;

                    strTable.Append("<div class='row table-wrapper-scroll-y'>");

                    
                    #region TABLE_DETAIL

                    strTable.Append("<table width='" + tamanio_table.ToString() + "px;' border='1' class='table-striped table-hover table-fixed table_content'>");
                    strTable.Append("<thead>");
                    strTable.Append("<tr>");
                    strTable.Append("<td></td>");
                    if (o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                    {
                        strTable.Append("<td align='center' class='text-center tr_header' colspan=" + o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count() * 2 + ">Cursos de especialidad</td>");
                    }
                    strTable.Append("</tr>");

                    strTable.Append("<tr>");
                    strTable.Append("<td class='text-center tr_header' style='height:100px;'>NOMBRE</td>");
                    if (o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                    {
                        foreach (var Especialidad in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                        {
                            strTable.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.NOMBRE_ESPECIALIDAD + "</td>");
                        }
                    }
                    strTable.Append("</tr>");

                    //inicio el recorreido de inspectortes del area


                    //fin de recorreido de inspectores del area

                    strTable.Append("<tr>");
                    strTable.Append("<td class='text-center tr_header'><div style='width:332px;'>" + item.DES_COORDINACION + "</div></td>");

                    if (o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                    {
                        foreach (var Especialidad in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                        {
                            strTable.Append("<td colspan='2' class='text-center tr_header' style='width:240px;'>" + Especialidad.STR_FRECUENCIA + "</td>");
                        }
                    }

                    strTable.Append("</tr>");


                    strTable.Append("</thead>");

                    strTable.Append("</tbody>");

                    foreach (var trabajador in o_DireccionCoordinacion.l_GENM_TRABAJADOR.Where(x=>x.ID_DIRECCION_MTC == item.ID_DIRECCION_MTC && x.ID_COORDINACION_TECNICA == item.ID_COORDINACION_TECNICA).OrderBy(p=>p.FULLNAME_PERSONA_NATURAL))
                    {
                        strTable.Append("<tr>");
                        strTable.Append("<td class='td_nombre' style='width:350px;'>");
                        strTable.Append("<div class='foto'> <img class='customer-photo' src='data:image/png;base64," + trabajador.ARCHIVO_FOTO + "'/></div><div class='text-content'>" + trabajador.FULLNAME_PERSONA_NATURAL + "<br><a style='cursor:pointer;' href='#' data-url='/Main/CursosColaborador?XID_TRABAJADOR=" + trabajador.XID_TRABAJADOR + "' title='VER SU CAPACITACIÓN / ESPECIALIZACIÓN' class='modalMTC text-primary'>Ver su Capacitación</a></div>");
                        strTable.Append("</td>");

                        if (o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.Count > 0)
                        {
                            //Calculamos las fechas de los trabajadores

                            List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Especialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(trabajador.XID_TRABAJADOR);

                            foreach (var Especialidad in o_Cursos_Especialidad.l_GEND_PROGRAMA_ESPECIALIDAD.OrderBy(p => p.NOMBRE_ESPECIALIDAD))
                            {
                                List<T_GEND_PROGRAMA_ESPECIALIDAD> new_especialidad = l_Especialidad.Where(p => p.ID_DPROGRAMA_ESPECIALIDAD == Especialidad.ID_DPROGRAMA_ESPECIALIDAD).ToList();

                                if (new_especialidad.First().FLG_REQUISITO)
                                {
                                    //Fecha
                                    strTable.Append("<td class='text-center tr_select' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                    //Curso
                                    strTable.Append("<td style='width:120px;' class='tr_select'>");
                                    strTable.Append("<div align='center'>");
                                    if (new_especialidad.First().ID_CAPACITACION_PERSONAL != 0)
                                        strTable.Append("<a class='btn btn-primary btn-xs' onclick=ViewLastCap('" + new_especialidad.First().XID_CAPACITACION_PERSONAL + "') data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>");
                                    if (new_especialidad.First().SEMAFORO != "White")
                                        strTable.Append("&nbsp;<span class='badge' style='background-color:" + new_especialidad.First().SEMAFORO + "'>&nbsp;&nbsp;</span></div>");
                                    strTable.Append("</div>");

                                    strTable.Append("</td>");
                                }
                                else
                                {
                                    //Fecha
                                    strTable.Append("<td class='text-center' style='width:120px;'>" + new_especialidad.First().STR_FEC_CAPACITACION + "</td>");
                                    //Curso
                                    strTable.Append("<td style='width:120px;'>");
                                    strTable.Append("<div align='center'>");
                                    if (new_especialidad.First().ID_CAPACITACION_PERSONAL != 0)
                                        strTable.Append("<a class='btn btn-primary btn-xs' onclick=ViewLastCap('" + new_especialidad.First().XID_CAPACITACION_PERSONAL + "') data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>");
                                    if (new_especialidad.First().SEMAFORO != "White")
                                        strTable.Append("&nbsp;<span class='badge' style='background-color:" + new_especialidad.First().SEMAFORO + "'>&nbsp;&nbsp;</span></div>");
                                    strTable.Append("</div>");

                                    strTable.Append("</td>");
                                }

                            }
                        }

                        strTable.Append("</tr>");
                    }
                    strTable.Append("</tbody>");

                    strTable.Append("</table>");

                    #endregion

                    
                    //Fin BODY


                    strTable.Append("</div>");
                    strTable.Append("</div>");
                    strTable.Append("</div>");
                    strTable.Append("</div>");

                    strTable.Append("</div>");
                    strTable.Append("</div>");
                }



            }
            else
            {
                strTable.Append("<div class='alert alert-info'>");
                strTable.Append("<p class='text-left'><span class='fa fa-info-circle'></span>&nbsp;No existe inspectores registrados en esta cordinación.</p>");
                strTable.Append("</div>");
            }

            return strTable;
        }

        /// <summary>
        /// Obtiene el listado de Trabajadores y el listado de Areas Correspondientes a la coordinacion Tecnica Indicada
        /// </summary>
        /// <param name="XID_DIRECCION_MTC_RRHH"></param>
        /// <param name="XID_COORDINACION_TECNICA_RRHH"></param>
        /// <returns></returns>
        public T_GEND_DIRECCION_COORDINACION PRD_EXPORT_PROG_ESPECIALIZACION(string XID_DIRECCION_MTC_RRHH, string XID_COORDINACION_TECNICA_RRHH)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_CONSOLIDADO_CAPACITACION(XID_DIRECCION_MTC_RRHH, XID_COORDINACION_TECNICA_RRHH);
        }

        /// <summary>
        /// Obtiene el listado de las especialidades de cada Trabajador con cargo de Inspector
        /// </summary>
        /// <param name="XID_TRABAJADOR"></param>
        /// <returns></returns>
        public List<T_GEND_PROGRAMA_ESPECIALIDAD> PRD_EXPORT_ESPECIALIDAD(string XID_TRABAJADOR)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(XID_TRABAJADOR);
        }

        /// <summary>
        /// DEVUELVE LAS ESPECIALIDADES DE LOS INSPECTORES SEGUN SU PROGRAMA DE ESPECIALIZACIÓN
        /// </summary>
        /// <param name="XID_DIRECCION_MTC"></param>
        /// <param name="XID_COORDINACION_TECNICA"></param>
        /// <returns></returns>
        public T_GEND_DIRECCION_COORDINACION PRD_RPT_CONSOLIDADO_CURSOS_ESPECIALIDAD (string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_RPT_CONSOLIDADO_CURSOS_ESPECIALIDAD(XID_DIRECCION_MTC, XID_COORDINACION_TECNICA);
        }

    }
}
