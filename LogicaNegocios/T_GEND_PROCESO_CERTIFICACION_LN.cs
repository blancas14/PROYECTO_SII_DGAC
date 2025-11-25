using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PROCESO_CERTIFICACION_LN
    {
        public T_GENM_PERSONA_JURIDICA prd_Select_Solicitante(string XPERSONAJURIDICA)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_Select_EmpresaPresolicitud(XPERSONAJURIDICA);
        }
        public Dictionary<string, object> prd_Insert_InicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_Insert_InicioProceso(oProcesoCertificacion);
        }
        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_ProcesoEmpresa(string objFaseCertificacion, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_sel_pag_ProcesoEmpresa(objFaseCertificacion, objRazonSocial, page, pageSize);
        }
        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_ProcesoEmpresaRepo(string objFaseCertificacion, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_sel_pag_ProcesoEmpresaRepo(objFaseCertificacion, objRazonSocial, page, pageSize);
        }
        public T_GEND_PROCESO_CERTIFICACION prd_det_InicioProceso (T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_det_InicioProceso(obj_GEND_PROCESO_CERTIFICACION);
        }
        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Proceso(T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_DetalleCab_Proceso(obj_GEND_PROCESO_CERTIFICACION);
        }
        public Dictionary<string, object> prd_AprobarFase (T_GEND_PROCESO_CERTIFICACION OBJ)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_AprobarFase(OBJ);
        }

        public Dictionary<string, object> prd_Update_InicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_Update_InicioProceso(oProcesoCertificacion);
        }

        public Dictionary<string , object> prd_Remove_Proceso (T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_Remove_Proceso(o_GEND_PROCESO_CERTIFICACION);
        }

        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Certificacion(T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_DetalleCab_Certificacion(obj_GEND_PROCESO_CERTIFICACION);
        }


        public StringBuilder prd_Get_Report_Export(T_GEND_PROCESO_CERTIFICACION o_prd_DetalleCab_Certificacion)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            StringBuilder strTableGroupHeader = new StringBuilder();
            StringBuilder strTableGroupFooter = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            //cABECERA
            T_GEND_PROCESO_CERTIFICACION T_Gend_proceso_Certificacion = new T_GEND_PROCESO_CERTIFICACION_DA().prd_DetalleCab_Certificacion(o_prd_DetalleCab_Certificacion);

            string color1 = "#31A0C9";
            string color2 = "#EDB841";
            string color3 = "#F6F363";
            string color4 = "#ABCC9F";
            string color5 = "#AEB1B3";
            string color = "";
            int _rows_fase1 = 0;
            

            foreach (T_MAE_FASE_CERTIFICACION  obj_FaseCertificacion in T_Gend_proceso_Certificacion.l_Orden_Fase)
            {
                //CABECERA

                if (obj_FaseCertificacion.ORDEN == 1) color = color1;
                if (obj_FaseCertificacion.ORDEN == 2) color = color2;
                if (obj_FaseCertificacion.ORDEN == 3) color = color3;
                if (obj_FaseCertificacion.ORDEN == 4) color = color4;
                if (obj_FaseCertificacion.ORDEN == 5) color = color5;

                strBodyBegin.Clear();
                strBodyBegin.Append("<table  border=1 width='100%'>");

                strBodyBegin.Append("<tr style='background-color:" + color + "'>");
                strBodyBegin.Append("<th style='text-align:center;' width='250px;'>" + obj_FaseCertificacion.DESCRIPCION_CORTA + "</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='300px;'>Doc. Solicitante</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='200px;'>S.T.D</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='200px;'>Fecha<br>Ingreso</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='350px;'>Contenido o Resumen</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='200px;'>Fecha <br>Designación</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='300px;'>Doc. DGAC</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='200px;'>Fecha <br>Oficio</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='100px;'>T.E.R.</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='450px;'>Contenido o Resumen</th>");
                strBodyBegin.Append("<th style='text-align:center;' width='300px;'>Obs. ó comentario</th>");
                strBodyBegin.Append("</tr>");

                strTable.Append(strBodyBegin.ToString());
                //CUERPO
                //lISTADO DE rEUNIONES
                List<T_GENM_CERTIF_REUNIONES> L_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_sel_pag_Hactividades(T_Gend_proceso_Certificacion.XID_CETIFICACION, obj_FaseCertificacion.XID_FASE_CERTIFICACION, 1, 999);
                _rows_fase1 = L_REUNIONES.Count();

                strTableBody.Clear();
                int flg_row = 1;

                foreach (T_GENM_CERTIF_REUNIONES obj_Reunion in L_REUNIONES)
                {
                    if (obj_FaseCertificacion.ORDEN == 1)
                    {
                        if (flg_row == 1)
                        {
                            strTableBody.Append("<tr>");
                            strTableBody.Append("<th style='background-color:"+color1+"' rowspan=" + _rows_fase1 + ">Pre  Solicitud</th>");
                            strTableBody.Append("<th>" + obj_Reunion.DOC_NUM_ORIGEN_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.DOC_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.FEC_INGRESO + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.ASUNTO_DOC_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.XFECHA_DESIGNACION + "</th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("</tr>");
                            flg_row = 2;
                        }
                        else
                        {
                            strTableBody.Append("<tr>");
                            strTableBody.Append("<th>" + obj_Reunion.DOC_NUM_ORIGEN_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.DOC_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.FEC_INGRESO + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.ASUNTO_DOC_STD + "</th>");
                            strTableBody.Append("<th>" + obj_Reunion.XFECHA_DESIGNACION + "</th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("<th></th>");
                            strTableBody.Append("</tr>");
                        }
                    }
                    else
                    {
                        strTableBody.Append("<tr>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("<th>" + obj_Reunion.DOC_NUM_ORIGEN_STD + "</th>");
                        strTableBody.Append("<th>" + obj_Reunion.DOC_STD + "</th>");
                        strTableBody.Append("<th>" + obj_Reunion.FEC_INGRESO + "</th>");
                        strTableBody.Append("<th>" + obj_Reunion.ASUNTO_DOC_STD + "</th>");
                        strTableBody.Append("<th>" + obj_Reunion.XFECHA_DESIGNACION + "</th>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("<th></th>");
                        strTableBody.Append("</tr>");
                    }

                    
                    
                }

                strTable.Append(strTableBody.ToString());
                strBodyEnd.Clear();
                strBodyEnd.Append("</table>");
                strBodyEnd.Append("<br>");

                strTable.Append(strBodyEnd.ToString());
            }





            return strTable;

        }

        public T_GEND_PROCESO_CERTIFICACION prd_DetalleCab_Corta(string xid_proceso_certificacion)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_DetalleCab_Corta(xid_proceso_certificacion);
        }

        public Dictionary<string, object> PRD_INSERT_HCERTIF_TIMELINE(string XID_CERTIFICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().PRD_INSERT_HCERTIF_TIMELINE(XID_CERTIFICACION);
        }

        public List<T_GEND_PROCESO_CERTIFICACION> prd_sel_pag_TimeLine(string XID_CERTIDICACION)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_sel_pag_TimeLine(XID_CERTIDICACION);
        }

        public List<T_GEND_PROCESO_CERTIFICACION> prd_get_all_ProcesoEmpresa(string objFaseCertificacion, string objRazonSocial)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_GetAll_ProcesoEmpresa(objFaseCertificacion, objRazonSocial);
        }

        public List<T_GENM_ADJUNTO_CERTIF> prd_TreeList_AdjuntoCertif(string xIdCertidicacion)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_TreeList_AdjuntoCertif(xIdCertidicacion);
        }

        public List<T_GEND_HADJUNTO_ITEM_CERTIF> prd_TreeList_HAdjItemCertif(string xIdCertidicacion)
        {
            return new T_GEND_PROCESO_CERTIFICACION_DA().prd_TreeList_HAdjItemCertif(xIdCertidicacion);
        }
    }
}
