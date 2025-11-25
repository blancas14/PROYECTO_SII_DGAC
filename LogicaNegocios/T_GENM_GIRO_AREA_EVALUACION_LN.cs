using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_GIRO_AREA_EVALUACION_LN
    {
        public List<T_GENM_GIRO_AREA_EVALUACION> prd_sel_pag_GiroAreaEvaluacion(string XID_ID_GIRO, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_GIRO_AREA_EVALUACION_DA().prd_sel_pag_GiroAreaEvaluacion(XID_ID_GIRO, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_insert_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_TGENM_GIRO_AREA_EVALUACION)
        {
            return new T_GENM_GIRO_AREA_EVALUACION_DA().prd_insert_GiroAreaEvaluacion(o_TGENM_GIRO_AREA_EVALUACION);
        }
        public Dictionary<string, object> prd_Update_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_TGENM_GIRO_AREA_EVALUACION)
        {
            return new T_GENM_GIRO_AREA_EVALUACION_DA().prd_Update_GiroAreaEvaluacion(o_TGENM_GIRO_AREA_EVALUACION);
        }
        public T_GENM_GIRO_AREA_EVALUACION prd_Det_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_TGENM_GIRO_AREA_EVALUACION)
        {
            return new T_GENM_GIRO_AREA_EVALUACION_DA().prd_Det_GiroAreaEvaluacion(o_TGENM_GIRO_AREA_EVALUACION);
        }
        public List<T_GENM_GIRO_AREA_EVALUACION> prd_MSelectListaVerificacion(T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION)
        {
            return new T_GENM_GIRO_AREA_EVALUACION_DA().prd_MSelectListaVerificacion(o_GENM_GIRO_AREA_EVALUACION);
        }

        public StringBuilder rpt_SelectAreaEvaluacion(string Id_Id_ProcesoCertificacion)
        {

            StringBuilder strTable = new StringBuilder();

            List<T_GENM_GIRO_AREA_EVALUACION> l_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION_DA().prd_SelectAreaEvaluacion(Id_Id_ProcesoCertificacion);

            int tab = 1;

            if(l_GENM_GIRO_AREA_EVALUACION.Count()>0)
            {
                //CABECERA
                strTable.Append("<div>");
                strTable.Append("<ul class='nav nav-tabs' id='tabReporte'>");
                foreach (T_GENM_GIRO_AREA_EVALUACION obj_Area in l_GENM_GIRO_AREA_EVALUACION)
                {
                    string id_tree="tree_"+obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_').ToUpper();
                    if (tab == 1)
                    {
                        strTable.Append("<li class='active'><a data-target='#" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "' data-toggle='tab' onClick = RemoveSelected('"+id_tree+"');>" + obj_Area.DESC_AREA_EVALUACION + "</a></li>");
                        tab = 2;
                    }
                    else
                    {
                        strTable.Append("<li><a data-target='#" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "' data-toggle='tab' onClick = RemoveSelected('" + id_tree + "');>" + obj_Area.DESC_AREA_EVALUACION + "</a></li>");
                    }
                    

                }
                strTable.Append("</ul>");
                strTable.Append("</div>");

                //DETALLE
                tab = 1;

                strTable.Append("<div class='tab-content'>");
                foreach (T_GENM_GIRO_AREA_EVALUACION obj_Area in l_GENM_GIRO_AREA_EVALUACION)
                {
                    if (tab == 1)
                    {
                        strTable.Append("<div class='tab-pane active' id='" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "'>");
                        strTable.Append("<p><br></p>");
                        strTable.Append("<div id='tree_" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "' class='tree_view' data_tree='"+obj_Area.XID_GIRO_AREA_EVALUACION+"'>");
                        strTable.Append("<H3>" + obj_Area.DESC_AREA_EVALUACION + "</H3>");
                        strTable.Append("</div>");
                        strTable.Append("<p><br><br></p>");
                        strTable.Append("</div>");
                        tab = 2;
                    }
                    else
                    {
                        strTable.Append("<div class='tab-pane' id='" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "'>");
                        strTable.Append("<p><br></p>");
                        strTable.Append("<div id='tree_" + obj_Area.DESC_AREA_EVALUACION.Replace(' ', '_') + "' class='tree_view' data_tree='" + obj_Area.XID_GIRO_AREA_EVALUACION + "'>");
                        strTable.Append("<H3>" + obj_Area.DESC_AREA_EVALUACION + "</H3>");
                        strTable.Append("</div>");
                        strTable.Append("<p><br><br></p>");
                        strTable.Append("</div>");
                    }
                }
                strTable.Append("</div>");


            }
            else
            {
                strTable.Append("<div>El <strong>Giro</strong> asignado al <strong>Proceso de Certificación</strong>  no tiene asignado areas de conocimiento :)</div>");
            }

            return strTable;
        }

    }
}
