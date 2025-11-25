using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using UtilFactoria;
namespace LogicaNegocios
{
    public class T_GEND_REPORTE_JIAC_LN
    {
        public StringBuilder prd_Get_Report_Detail1(string id_tipo_infractor, string id_infractor, string cat_infraccion, string flg_aprobado, string fec_hecho_ini, string fec_hecho_fin, string Id_Tram_Mesa, string num_Docu, string I_Ano_Mesa, string num_Exp, string I_Ano_Exp)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableHeader = new StringBuilder();
            
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            T_GEND_REPORTE_JIAC T_Gend_Reporte_Jiac = new T_GEND_REPORTE_JIAC_DA().prd_Get_Report_Detail1(id_tipo_infractor, id_infractor, cat_infraccion, flg_aprobado, fec_hecho_ini, fec_hecho_fin, Id_Tram_Mesa, num_Docu, I_Ano_Mesa, num_Exp, I_Ano_Exp);

            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Junta de Infracciones</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<div class='col-md-2' align=left;>");
            strBodyBegin.Append("<img src='"+Variables.LogoMTC_xs+"' height='45px;'>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("<div class='col-md-12' style='font-family: Arial-Narrow;text-align: center;'>");
            strBodyBegin.Append("<p><h2><strong>SITUACIÓN ACTUAL DE EXPEDIENTES</strong></h2>");
            strBodyBegin.Append("Fecha: "+DateTime.Now.Date.ToString("dd/MM/yyyy") + " " + DateTime.Now.ToString("HH:mm:ss"));
            strBodyBegin.Append("</p>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</div>");
            strTable.Append(strBodyBegin.ToString());

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");
            strBodyEnd.Append("<br>");
            strBodyEnd.Append("<br>");
            strTable.Append(strBodyEnd.ToString());

            strTable.Append("<div>");
            strTable.Append("<table border=2  width=' 12000px'>");
            strTable.Append("<thead>");

            //cabecera

            //FILA 0
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th  colspan=23 style='background-color: #202452;text-align: center; color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES DE AERONAUTICA CIVIL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=7 style='background-color: #4D3464;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ASESOR TÉCNICO AERONÁUTICO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #AA6024;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("VICE MINISTERIO DE TRANSPORTES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #126468;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("PROCURADURÍA PUBLICA MTC");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=4 style='background-color: #840B37;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("EJECUTOR COACTIVO DEL MTC");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=2 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES DE AERONAUTICA CIVIL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='300px' rowspan=4 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ARCHIVO / SANCION FINAL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='300px' rowspan=4 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ESTADO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("</tr>");

            //FILA 1
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th  colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("REGISTRO DEL DOCUMENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("DATOS DEL INFRACTOR");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("INFRACCION");
            strTableHeader.Append("</th>");


            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("ORIGEN DEL SOMETIMIENTO");
            strTableHeader.Append("</th>");


            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("SOMETIMIENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("DICTAMEN");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=8 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("RESOLUCION DIRECTORAL");
            strTableHeader.Append("</th>");


            //

            strTableHeader.Append("<th colspan=7 style='background-color: #A082B6;text-align: center;'>");
            strTableHeader.Append("RECURSO DE RECONSIDERACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #EFAC76;text-align: center;'>");
            strTableHeader.Append("RECURSO DE APELACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("PRONTO PAGO (-25%) / PAGO DE MULTA ");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #75DBD6;text-align: center;'>");
            strTableHeader.Append("PROCESO CONTENCIOSO ADMINISTRATIVO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=4 style='background-color: #DB868E;text-align: center;'>");
            strTableHeader.Append("PROCEDIMIENTO DE COBRANZA COACTIVA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("SUSPENSIÓN PERSONAL AERONÁUTICO");
            strTableHeader.Append("</th>");



            strTableHeader.Append("</tr>");
            //FILA 2
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("N° DE EXPEDIENTE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("RAZ.SOCIAL/NOMBRE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("CATEGORIA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='400px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DESCRIPCION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("LUGAR");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='120px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DEL HECHO");
            strTableHeader.Append("</th>");

            //origen del sometimiento
            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("AREA SOLICITANTE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE INICIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //SOMETIMIENTO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            //DICTAMEN
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("NÚMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //RESOLUCION DIRECTORAL
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("NÚMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DISPOSICION / SANCION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' colspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("MONTO / TIEMPO");
            strTableHeader.Append("</th>");

            //RECURSO DE RECONSIDERACION
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='1150px'colspan=6 style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("RESOLUCION");
            strTableHeader.Append("</th>");

            //RECURSO DE APELACION
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='750px' colspan=4 style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("RESOLUCION");
            strTableHeader.Append("</th>");

            //PRONTO PAGO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TIPO DE PAGO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("MONTO S/.");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("RECIBO DE ACOTACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //PROCESO CONTENCIOSO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("N° DE EXPEDIENTE JUDICIAL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("SENTENCIA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("OBSERVACIONES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //PROCEDIEMINTO DE COBRANZA COACTIVA

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='400px' colspan=3 style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("PAGO");
            strTableHeader.Append("</th>");

            //SUSPENSION

            strTableHeader.Append("<th width='250px' style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE SUSPENSION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("</tr>");



            //FILA 3
            strTableHeader.Append("<tr>");

            //RESOLUCION DIRECTORAL
            strTableHeader.Append("<th style='background-color: #AFDADB;text-align: center;' width='100px;'>");
            strTableHeader.Append("N°");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th style='background-color: #AFDADB;text-align: center;' width='100px;'>");
            strTableHeader.Append("UNIDAD");
            strTableHeader.Append("</th>");

            //RECURSO DE RECONSIDERACON

            strTableHeader.Append("<th width='250px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("NUMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("RESULTADO");
            strTableHeader.Append("</th>");

            //RECURSO DE APELCACION

            strTableHeader.Append("<th width='250px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("NUMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("RESULTADO");
            strTableHeader.Append("</th>");

            //COBRANZA COACTIVA

            strTableHeader.Append("<th width='150px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("MONTO S/.");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("RECIBO DE ACOTACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //SUSPENCION
            strTableHeader.Append("<th width='250px' style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("N° SPLIYAD");
            strTableHeader.Append("</th>");


            strTableHeader.Append("</tr>");


            List<T_GENM_INFRACCION> l_Infraccion = new List<T_GENM_INFRACCION>();

            l_Infraccion = T_Gend_Reporte_Jiac.l_T_Genm_Infraccion;


            foreach (T_GENM_INFRACCION obj_Infraccion in l_Infraccion)
            {
                strTableHeader.Append("<tr>");

                strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOC_INI.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='200px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOC_EXP.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='300px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.NOM_INFRACTOR.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='250px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.CATEGORIA_INFRACTOR.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='300px' style='text-align: left;margin-left:10px;'>");
                strTableHeader.Append(obj_Infraccion.DESCRIPCION.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='200px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.LUGAR_INFRACCION.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.STR_FECHA_HECHO.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.AREA_SOLICITANTE.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOCU_INICIO.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.STR_FECHA_SOME.ToString().Trim());
                strTableHeader.Append("</td>");


                //SOMETIMIENTO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16).Count() > 0)
                {
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>"+obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim()+"</li>");  
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                   

                    /*
                    strTableHeader.Append("<td colspan=3 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");


                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");
                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");
                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */ 
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }




                //DICTAMEN

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9).Count() > 0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");
                    
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=2 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");
                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");
                        
                        //strTableHeader.Append("<th width='150px' style='text-align: center;'>");
                        //strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        //strTableHeader.Append("</th>");
                        
                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }


                //RESOLUCION DIRECTORAL

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11).Count() > 0)
                {
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_SANCION.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_CANTIDAD.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_UNIDAD.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*
                    strTableHeader.Append("<td colspan=8 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_SANCION.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_CANTIDAD.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_UNIDAD.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }




                //RECURSO DE RECONSIDERACION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5).Count() > 0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    
                    /*
                    strTableHeader.Append("<td colspan=7 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");


                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */


                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }




                //RECURSO DE APELACION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2).Count() > 0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*
                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }



                //PRONTO PAGO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12).Count() > 0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_MONTO_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NRO_RECIBO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_MONTO_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NRO_RECIBO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }



                //PROCESO CONTENCIOSO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3).Count() > 0)
                {
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_EXPEDIENTE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_OBS_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'></li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");



                    /*
                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_EXPEDIENTE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='300px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_OBS_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append("");
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                     */ 
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }




                //PAGOS COACTIVO

                if (T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION).Count() > 0)
                {
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_MONTO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_RECIBO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.STRFEC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*strTableHeader.Append("<td colspan=4 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_MONTO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_RECIBO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.STRFEC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }



                //SUSPENCION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17).Count() > 0)
                {
                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=2 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }



                foreach (T_GENM_INFRACCION obj_resumen in T_Gend_Reporte_Jiac.l_T_Genm_Infraccion.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                {
                    strTableHeader.Append("<td width='300px' style='text-align: center;'>");
                    strTableHeader.Append(obj_resumen.OBSERVACION);
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td  width='300px' style='text-align: center;background-color:" + obj_resumen.COLOR + ";'>");
                    strTableHeader.Append(obj_resumen.DESC_ESTADO);
                    strTableHeader.Append("</td>");
                }





                strTableHeader.Append("</tr>");
            }



            strTable.Append(strTableHeader.ToString());



            strTable.Append("</thead>");
            strTable.Append("</table>");
            strTable.Append("</div>");

            return strTable;
        }



        public StringBuilder prd_Get_Report_Situacion(string id_Unidad_Organica, string id_Unidad_Accion)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableHeader = new StringBuilder();

            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            T_GEND_REPORTE_JIAC T_Gend_Reporte_Jiac = new T_GEND_REPORTE_JIAC_DA().prd_Get_Report_Situacion(id_Unidad_Organica, id_Unidad_Accion);

            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Junta de Infracciones</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<div class='col-md-2' align=left;>");
            strBodyBegin.Append("<img src='"+Variables.LogoMTC_xs+"' height='45px;'>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("<div class='col-md-12' style='font-family: Arial-Narrow;text-align: center;'>");
            strBodyBegin.Append("<p><h2><strong>SITUACIÓN ACTUAL DE EXPEDIENTES</strong></h2>");
            strBodyBegin.Append("Fecha: " + DateTime.Now.Date.ToString("dd/MM/yyyy") + " " + DateTime.Now.ToString("HH:mm:ss"));
            strBodyBegin.Append("</p>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</div>");

            strTable.Append(strBodyBegin.ToString());

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");
            strBodyEnd.Append("<br>");
            strBodyEnd.Append("<br>");
            strTable.Append(strBodyEnd.ToString());

            strTable.Append("<div>");
            strTable.Append("<table border=2  width=' 12000px'>");
            strTable.Append("<thead>");

            //cabecera

            //FILA 0
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th  colspan=23 style='background-color: #202452;text-align: center; color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES DE AERONAUTICA CIVIL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=7 style='background-color: #4D3464;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ASESOR TÉCNICO AERONÁUTICO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #AA6024;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("VICE MINISTERIO DE TRANSPORTES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=5 style='background-color: #126468;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("PROCURADURÍA PUBLICA MTC");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=4 style='background-color: #840B37;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("EJECUTOR COACTIVO DEL MTC");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  colspan=2 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("JUNTA DE INFRACCIONES DE AERONAUTICA CIVIL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='300px' rowspan=4 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ARCHIVO / SANCION FINAL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='300px' rowspan=4 style='background-color: #202452;text-align: center;color: #FFFFFF;'>");
            strTableHeader.Append("ESTADO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("</tr>");

            //FILA 1
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th  colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("REGISTRO DEL DOCUMENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("DATOS DEL INFRACTOR");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("INFRACCION");
            strTableHeader.Append("</th>");


            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("ORIGEN DEL SOMETIMIENTO");
            strTableHeader.Append("</th>");


            strTableHeader.Append("<th colspan=3 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("SOMETIMIENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("DICTAMEN");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=8 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("RESOLUCION DIRECTORAL");
            strTableHeader.Append("</th>");


            //

            strTableHeader.Append("<th colspan=7 style='background-color: #A082B6;text-align: center;'>");
            strTableHeader.Append("RECURSO DE RECONSIDERACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #EFAC76;text-align: center;'>");
            strTableHeader.Append("RECURSO DE APELACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("PRONTO PAGO (-25%) / PAGO DE MULTA ");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=5 style='background-color: #75DBD6;text-align: center;'>");
            strTableHeader.Append("PROCESO CONTENCIOSO ADMINISTRATIVO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=4 style='background-color: #DB868E;text-align: center;'>");
            strTableHeader.Append("PROCEDIMIENTO DE COBRANZA COACTIVA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th colspan=2 style='background-color: #508CC1;text-align: center;'>");
            strTableHeader.Append("SUSPENSIÓN PERSONAL AERONÁUTICO");
            strTableHeader.Append("</th>");



            strTableHeader.Append("</tr>");
            //FILA 2
            strTableHeader.Append("<tr>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("N° DE EXPEDIENTE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("RAZ.SOCIAL/NOMBRE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("CATEGORIA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='400px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DESCRIPCION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("LUGAR");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='120px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DEL HECHO");
            strTableHeader.Append("</th>");

            //origen del sometimiento
            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("AREA SOLICITANTE");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE INICIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //SOMETIMIENTO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            //DICTAMEN
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("NÚMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //RESOLUCION DIRECTORAL
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("NÚMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DISPOSICION / SANCION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' colspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("MONTO / TIEMPO");
            strTableHeader.Append("</th>");

            //RECURSO DE RECONSIDERACION
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='1150px'colspan=6 style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("RESOLUCION");
            strTableHeader.Append("</th>");

            //RECURSO DE APELACION
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='750px' colspan=4 style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("RESOLUCION");
            strTableHeader.Append("</th>");

            //PRONTO PAGO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("TIPO DE PAGO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("MONTO S/.");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("RECIBO DE ACOTACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //PROCESO CONTENCIOSO
            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("N° DE EXPEDIENTE JUDICIAL");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("SENTENCIA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='300px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("OBSERVACIONES");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' rowspan=2 style='background-color: #C6E3E0;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //PROCEDIEMINTO DE COBRANZA COACTIVA

            strTableHeader.Append("<th width='250px' rowspan=2 style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("TRAMITE DOCUMENTARIO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th  width='400px' colspan=3 style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("PAGO");
            strTableHeader.Append("</th>");

            //SUSPENSION

            strTableHeader.Append("<th width='250px' style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE SUSPENSION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' rowspan=2 style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            strTableHeader.Append("</tr>");



            //FILA 3
            strTableHeader.Append("<tr>");

            //RESOLUCION DIRECTORAL
            strTableHeader.Append("<th style='background-color: #AFDADB;text-align: center;' width='100px;'>");
            strTableHeader.Append("N°");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th style='background-color: #AFDADB;text-align: center;' width='100px;'>");
            strTableHeader.Append("UNIDAD");
            strTableHeader.Append("</th>");

            //RECURSO DE RECONSIDERACON

            strTableHeader.Append("<th width='250px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("NUMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='250px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("DOCUMENTO DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' style='background-color: #D9CCDC;text-align: center;'>");
            strTableHeader.Append("RESULTADO");
            strTableHeader.Append("</th>");

            //RECURSO DE APELCACION

            strTableHeader.Append("<th width='250px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("NUMERO");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("FECHA DE EMISION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("FECHA DE NOTIFICACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='200px' style='background-color: #E9CEAB;text-align: center;'>");
            strTableHeader.Append("RESULTADO");
            strTableHeader.Append("</th>");

            //COBRANZA COACTIVA

            strTableHeader.Append("<th width='150px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("MONTO S/.");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='150px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("RECIBO DE ACOTACION");
            strTableHeader.Append("</th>");

            strTableHeader.Append("<th width='100px' style='background-color: #E7BAC1;text-align: center;'>");
            strTableHeader.Append("FECHA");
            strTableHeader.Append("</th>");

            //SUSPENCION
            strTableHeader.Append("<th width='250px' style='background-color: #AFDADB;text-align: center;'>");
            strTableHeader.Append("N° SPLIYAD");
            strTableHeader.Append("</th>");


            strTableHeader.Append("</tr>");


            List<T_GENM_INFRACCION> l_Infraccion = new List<T_GENM_INFRACCION>();

            l_Infraccion = T_Gend_Reporte_Jiac.l_T_Genm_Infraccion;


            foreach (T_GENM_INFRACCION obj_Infraccion in l_Infraccion)
            {
                strTableHeader.Append("<tr>");

                strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOC_INI.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOC_EXP.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='300px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.NOM_INFRACTOR.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='250px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.CATEGORIA_INFRACTOR.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='300px' style='text-align: left;margin-left:10px;'>");
                strTableHeader.Append(obj_Infraccion.DESCRIPCION.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='200px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.LUGAR_INFRACCION.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.STR_FECHA_HECHO.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: left;'>");
                strTableHeader.Append(obj_Infraccion.AREA_SOLICITANTE.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.NUM_DOCU_INICIO.ToString().Trim());
                strTableHeader.Append("</td>");

                strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                strTableHeader.Append(obj_Infraccion.STR_FECHA_SOME.ToString().Trim());
                strTableHeader.Append("</td>");


                //SOMETIMIENTO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=3 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");


                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 16))  //SOMETIMIENTO
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");
                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");
                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else{
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

               


                //DICTAMEN

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=2 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 9))  //EMISION DE DICTAMEN
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");
                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");
                        
                        //strTableHeader.Append("<th width='150px' style='text-align: center;'>");
                        //strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        //strTableHeader.Append("</th>");
                        
                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */
                }
                else{
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }
                

                //RESOLUCION DIRECTORAL

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_SANCION.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_CANTIDAD.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_UNIDAD.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*
                    strTableHeader.Append("<td colspan=8 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 11))  //NOTIFICACION DE RD
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_SANCION.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_CANTIDAD.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_UNIDAD.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else{
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

                


                //RECURSO DE RECONSIDERACION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*
                    strTableHeader.Append("<td colspan=7 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 6 && p.ID_UNIDAD_ACCION == 5))  //COPIA DE EXPEDIENTE
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_NOTI.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");


                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

                


                //RECURSO DE APELACION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");


                    /*
                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 3 && p.ID_UNIDAD_ACCION == 2))  //RECURSO DE APELACION
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE_S.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_NOTIFICACION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else{
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

                

                //PRONTO PAGO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12).Count()>0)
                {


                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_MONTO_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NRO_RECIBO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*

                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 12))  //PAGO DE MULTAS
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_MONTO_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NRO_RECIBO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */


                }else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

                

                //PROCESO CONTENCIOSO

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_EXPEDIENTE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_OBS_RESULTADO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'></li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=5 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 4 && p.ID_UNIDAD_ACCION == 3))  //PROCESO CONTENCIOSO
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_NUM_DOC_REC.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='200px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_EXPEDIENTE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DESC_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='300px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_OBS_RESULTADO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append("");
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }

                


                //PAGOS COACTIVO

                if (T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_MONTO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.RPT_RECIBO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_pagos.STRFEC_PAGO.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=4 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_PAGOS_INFRACCION obj_pagos in T_Gend_Reporte_Jiac.l_TGend_Pagos_Coactivo.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION))
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_MONTO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='150px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.RPT_RECIBO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_pagos.STRFEC_PAGO.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                    */

                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }
                


                //SUSPENCION

                if (T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17).Count()>0)
                {

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td>");
                    strTableHeader.Append("<ul class='list-group'>");
                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<li class='list-group-item-JIAC'>" + obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim() + "</li>");
                    }
                    strTableHeader.Append("</ul>");
                    strTableHeader.Append("</td>");

                    /*
                    strTableHeader.Append("<td colspan=2 >");

                    strTableHeader.Append("<table border=1 width='100%;'>");

                    foreach (T_GEND_DISPOSICION_INFRACCION obj_disposiciones in T_Gend_Reporte_Jiac.l_T_Gend_Disposicion_Infrac.Where(p => p.ID_INFRACCION == obj_Infraccion.ID_INFRACCION && p.ID_UNIDAD_ORGANICA == 7 && p.ID_UNIDAD_ACCION == 17))   //SUSPENCION
                    {
                        strTableHeader.Append("<tr style='height: 30px;'>");

                        strTableHeader.Append("<td width='250px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_DOC_TRAMITE.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("<td width='100px' style='text-align: center;'>");
                        strTableHeader.Append(obj_disposiciones.RPT_FEC_EMISION_DIS.ToString().Trim());
                        strTableHeader.Append("</td>");

                        strTableHeader.Append("</tr>");
                    }

                    strTableHeader.Append("</table>");

                    strTableHeader.Append("</td>");
                     */ 
                     
                }
                else
                {
                    strTableHeader.Append("<td></td>");
                    strTableHeader.Append("<td></td>");
                }
                


                foreach (T_GENM_INFRACCION obj_resumen in T_Gend_Reporte_Jiac.l_T_Genm_Infraccion.Where(p=>p.ID_INFRACCION==obj_Infraccion.ID_INFRACCION))
                {
                    strTableHeader.Append("<td width='300px' style='text-align: center;'>");
                    strTableHeader.Append(obj_resumen.OBSERVACION);
                    strTableHeader.Append("</td>");

                    strTableHeader.Append("<td  width='300px' style='text-align: center;background-color:" + obj_resumen.COLOR + ";'>");
                    strTableHeader.Append(obj_resumen.DESC_ESTADO);
                    strTableHeader.Append("</td>");
                }
                
                strTableHeader.Append("</tr>");
            }

            strTable.Append(strTableHeader.ToString());

            strTable.Append("</thead>");
            strTable.Append("</table>");
            strTable.Append("</div>");

            return strTable;
        }

    }
}
