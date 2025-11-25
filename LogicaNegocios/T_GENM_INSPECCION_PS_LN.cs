using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_INSPECCION_PS_LN
    {
        public T_GENM_INSPECCION_PS prd_get_data_inspeccion_ps(T_GENM_INSPECCION_PS o_Inspeccion_PS)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_get_data_inspeccion_ps(o_Inspeccion_PS);
        }
        public Dictionary<string, object> prd_inserta_inspeccion_ps(T_GENM_INSPECCION_PS o_Inspeccion_PS, XElement xEleContenido, T_GENM_EJECUTOR_PS objEjecutor)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_inserta_inspeccion_ps(o_Inspeccion_PS, xEleContenido, objEjecutor);
        }
        public Dictionary<string, object> prd_update_inspeccion_ps(T_GENM_INSPECCION_PS o_Inspeccion_PS, XElement xEleContenido, T_GENM_EJECUTOR_PS objEjecutor)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_update_inspeccion_ps(o_Inspeccion_PS, xEleContenido, objEjecutor);
        }
        public T_GENM_INSPECCION_PS prd_sel_inspeccion_ps(string Id_Inspeccion_PS)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_sel_inspeccion_ps(Id_Inspeccion_PS);
        }

        public List<T_GENM_INSPECCION_PS> prd_rpt_inspeccion_cumpl_ps(string Id_Plan_Prueba_PS)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_rpt_inspeccion_cumpl_ps(Id_Plan_Prueba_PS);
        }

        public StringBuilder rptRegistroPS(string Id_Plan_Prueba_PS)
        {
            string LogoMTC = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
                        
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();



            List<T_GENM_INSPECCION_PS> l_Inspeccion_PS = new T_GENM_INSPECCION_PS_DA().prd_rpt_inspeccion_cumpl_ps(Id_Plan_Prueba_PS);

            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("</head>");

            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<img src='" + LogoMTC + "' style='float:left'/>");
            strBodyBegin.Append("<br style='clear:both;'>");
            strBodyBegin.Append("<br>");

            strBodyBegin.Append("<b><span style='font-family: Calibri; font-size: 12pt;color: red;'>REGISTRO DE PRUEBAS DE SEGURIDAD DE LA AVIACIÓN DEL AÑO " + l_Inspeccion_PS[0].DESC_ANIO.ToString() + " </span></b>");

            strBodyBegin.Append("<br>");
            strBodyBegin.Append("<br>");

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");

            strTable.Append(strBodyBegin.ToString());
           

            int totalrow = l_Inspeccion_PS.Count();

            if (totalrow == 0)
            {
                strTable.Append("table class='table table-striped table-bordered table-hover table-condensed'");

                strTable.Append("<tbody>");

                strTable.Append("<tr>");
                strTable.Append("<td colspan = '8' style='background-color: #337ab7;'>");                
                strTable.Append("NO SE ENCONTRO NINGUN REGISTRO");                
                strTable.Append("</td>");
                strTable.Append("</tr>");

                strTable.Append("</tbody>");

                strTable.Append("</table>");

                strTable.Append(strBodyEnd.ToString());
            }
            else
            {
                strTable.Append("<table class='table table-striped table-bordered table-hover table-condensed'>");
                strTable.Append("<thead>");
                strTable.Append("<tr>");

                strTable.Append("<th style='text-align: center;'>Mes</th>");
                strTable.Append("<th style='text-align: center;'>Lugar</th>");
                strTable.Append("<th style='text-align: center;'>Empresa</th>");
                strTable.Append("<th style='text-align: center;'>Tipo Prueba</th>");
                //strTable.Append("<th style='text-align: center;'>Nombre del Tipo de Prueba OACI</th>");
                strTable.Append("<th style='text-align: center;'>Fecha</th>");
                strTable.Append("<th style='text-align: center;'>Fecha de Envío</th>");
                strTable.Append("<th style='text-align: center;'>Inspector</th>");
                strTable.Append("<th style='text-align: center;'>Ejecutor</th>");

                strTable.Append("</tr>");

                strTable.Append("</thead>");

                strTable.Append("<tbody>");

                foreach (T_GENM_INSPECCION_PS objInspeccionPS in l_Inspeccion_PS)
                {

                    strTableBody.Append("<tr>");
                    
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.DESC_MES);
                    strTableBody.Append("</td>");
                    
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.DESC_CIUDAD);
                    strTableBody.Append("</td>");
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.RAZON_SOCIAL);
                    strTableBody.Append("</td>");                    
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.DESC_TIPO_PRUEBA);
                    strTableBody.Append("</td>");
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.XFECHA_PRUEBA);
                    strTableBody.Append("</td>");
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.XFECHA_OFICIO);
                    strTableBody.Append("</td>");
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.NOMBRE_INSPECTOR);
                    strTableBody.Append("</td>");
                                        
                    strTableBody.Append("<td>");
                    strTableBody.Append(objInspeccionPS.NOMBRE_EJECUTOR);
                    strTableBody.Append("</td>");
                    
                    strTableBody.Append("</tr>");

                }

                strTable.Append(strTableBody.ToString());

                strTable.Append("</tbody>");
                strTable.Append("</table>");
                strTable.Append(strBodyEnd.ToString());
            }

            return strTable;
        }
        public T_GENM_INSPECCION_PS prd_rpt_inspeccion_ps(string Id_Inspeccion)
        {
            return new T_GENM_INSPECCION_PS_DA().prd_rpt_inspeccion_ps(Id_Inspeccion);
        }

        public StringBuilder ListarPruebaSeguridad(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan_PS)
        {          
            
            StringBuilder strBodyBegin = new StringBuilder();

            T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan = new T_GENM_PLAN_PRUEBA_SEGURIDAD();

            o_Plan = new T_GENM_PLAN_PRUEBA_SEGURIDAD_LN().prd_get_all_inspeccion_ps(o_Plan_PS);


            strBodyBegin.Append("<div role='tabpanel' class='tab-pane active' id='listProgramadas'>");
            strBodyBegin.Append("<br />");
            strBodyBegin.Append("<div class='panel-group' id='accordion'>");

            int count = 0;
            string bg_color = "";

            foreach(var itemes in o_Plan.l_T_Mae_Mes.ToList())
            {
                count = count + 1;

                strBodyBegin.Append("<div class='panel panel-default'>");
                strBodyBegin.Append("<div class='panel-heading'>");
                strBodyBegin.Append("<a data-toggle='collapse' data-parent='#accordion' href='#" + itemes.DESCRIPCION + "'>" + " ");
                strBodyBegin.Append("<span class='glyphicon glyphicon-calendar'></span> <strong> " + itemes.DESCRIPCION + " </strong>" + " ");
                strBodyBegin.Append("</a>");
                strBodyBegin.Append("</div>");

                if (count == 1)
                {
                    strBodyBegin.Append("<div style='height: auto;' id='" + itemes.DESCRIPCION + "' class='panel-collapse collapse in listapanel'>");
                }
                else
                {
                    strBodyBegin.Append("<div style='height: auto;' id='" + itemes.DESCRIPCION + "' class='panel-collapse collapse listapanel'>");
                }

                strBodyBegin.Append("<div class='panel-body'>");
                strBodyBegin.Append("<div class='row'>");
                strBodyBegin.Append("<div class='col-sm-12 col-md-12'>");
                strBodyBegin.Append("<div class='table-responsive'>");
                strBodyBegin.Append("<table class='table  table-bordered table-condensed' id='tblContenido'>");
                strBodyBegin.Append("<thead>");
                strBodyBegin.Append("<tr>");
                strBodyBegin.Append("<th style='text-align:center;display:none;'></th>");
                strBodyBegin.Append("<th style='text-align:center;'>CIUDAD</th>");
                strBodyBegin.Append("<th style='text-align:center;'>EMPRESA</th>");
                strBodyBegin.Append("<th style='text-align:center;'>GIRO</th>");
                strBodyBegin.Append("<th style='text-align:center;'>TIPO PRUEBA</th>");
                strBodyBegin.Append("<th style='text-align:center;'>ACCIONES</th>");
                strBodyBegin.Append("</tr>");

                strBodyBegin.Append("</thead>");
                strBodyBegin.Append("<tbody>");

                foreach (var item in o_Plan.l_T_Plan_Anual_PS.Where(p => p.ID_MES == itemes.ID_MES).ToList())
                {
                    if (item.FLG_CUMPLIDO)
                    {
                        bg_color = "#20FC7A";
                    }
                    else
                    {
                        bg_color = "#F54944";
                    }

                    strBodyBegin.Append("<tr bgcolor=" +bg_color + ">");
                    strBodyBegin.Append("<td style='display:none;'>" + item.XID_PLAN_ANUAL_PS + "</td>");
                    strBodyBegin.Append("<td style='display:center;'>" + item.DESC_CIUDAD + "</td>");
                    strBodyBegin.Append("<td style='display:center;'>" + item.DESC_EMPRESA + "</td>");
                    strBodyBegin.Append("<td style='display:center;'>" + item.DESC_GIRO + "</td>");
                    strBodyBegin.Append("<td style='display:center;'>" + item.DESC_TIPO_PRUEBA + "</td>");
                    strBodyBegin.Append("<td style='text-align:center;'><a class='btn btn-primary btn-sm btnRegInspeccion' data-toggle='tooltip' onclick=verInspeccion('" + item.XID_PLAN_ANUAL_PS + "') data-placement='bottom' title='Ver Inspección'><span class='glyphicon glyphicon-eye-open'></span> Ver Inspección</a></td>");
                    strBodyBegin.Append("</tr>");

                }
                strBodyBegin.Append("</tbody>");
                strBodyBegin.Append("</table>");
                strBodyBegin.Append("</div>");
                strBodyBegin.Append("</div>");
                strBodyBegin.Append("</div>");
                strBodyBegin.Append("</div>");
                strBodyBegin.Append("</div>");
                strBodyBegin.Append("</div>");

            }

            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</div>");


            return strBodyBegin;
        }

    }
}
