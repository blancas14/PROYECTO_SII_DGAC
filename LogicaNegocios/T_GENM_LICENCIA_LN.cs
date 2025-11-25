using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_LICENCIA_LN
    {
        public Dictionary<string, object> prd_inserta_licencia(T_GENM_LICENCIA o_GENM_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_inserta_licencia(o_GENM_LICENCIA);
        }
        public StringBuilder  prd_sel_pag_licenciaHTML(string Id_Personal_Aeronautico)
        {
            StringBuilder c_Licencias = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();
            string value = "";
            List<T_GENM_LICENCIA> l_GENM_LICENCIA = new T_GENM_LICENCIA_DA().prd_sel_pag_licencia(Id_Personal_Aeronautico);

            if(l_GENM_LICENCIA.Count()>0)
            {
                t_head.Append("<table class='table table-bordered table_condensed'>");
                t_head.Append("<tr style='background-color:#ECECEC;'>");
                t_head.Append("<td align='center'>NRO</td>");
                t_head.Append("<td align='center'>LICENCIA</td>");
                t_head.Append("<td></td>");
                t_head.Append("</tr>");

                foreach (T_GENM_LICENCIA item in l_GENM_LICENCIA)
                {
                    t_body.Append("<tr>");
                    t_body.Append("<td>"+item.NRO_LICENCIA+"</td>");
                    t_body.Append("<td>" + item.TIPO_LICENCIA + "</td>");
                    t_body.Append("<td><div><button class='btn btn-primary btn-xs modalMTC' title='VER DETALLE DE LA LICENCIA' data-url='/Main/Licencia?xid_licencia=" + item.XID_LICENCIA + "'><i class='fa fa-search'></i></button></div></td>");
                    t_body.Append("</tr>");
                }
                t_footer.Append("</table>");

                c_Licencias.Append(t_head.ToString());
                c_Licencias.Append(t_body.ToString());
                c_Licencias.Append(t_footer.ToString());
            }
            else
            {
                c_Licencias.Append("No existen Licencias registradas.");
            }

            return c_Licencias;
        }
        
        public List<T_GENM_LICENCIA> prd_sel_pag_licencia(string Id_Personal_Aeronautico)
        {
            return new T_GENM_LICENCIA_DA().prd_sel_pag_licencia(Id_Personal_Aeronautico);
        }
         
        public T_GENM_LICENCIA prd_det_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_det_Licencia(o_TGENM_LICENCIA);
        }
        public Dictionary<string, object> prd_act_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_act_Licencia(o_TGENM_LICENCIA);
        }
        public Dictionary<string, object> prd_Eliminar_Licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_Eliminar_Licencia(o_TGENM_LICENCIA);
        }
        public Dictionary<string, object> prd_inserta_suspencion(T_GEND_SUSPENCION_LICENCIA o_TGEND_SUSPENCION_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_inserta_suspencion(o_TGEND_SUSPENCION_LICENCIA);
        }
        public Dictionary<string, object> prd_activar_licencia(T_GENM_LICENCIA o_TGENM_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_activar_licencia(o_TGENM_LICENCIA);
        }
        public List<T_GENM_LICENCIA> prd_select_Licencia(string Id_Personal_Aeronautico)
        {
            return new T_GENM_LICENCIA_DA().prd_select_Licencia(Id_Personal_Aeronautico);
        }
        public Dictionary<string, object> prd_Eliminar_Evaluacion_Lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_LICENCIA_DA().prd_Eliminar_Evaluacion_Lic(o_TGENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_Eliminar_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_HAB)
        {
            return new T_GENM_LICENCIA_DA().prd_Eliminar_Evaluacion_Hab(o_TGENM_EVALUACION_HAB);
        }

        public List<T_GENM_LICENCIA> prd_sel_pag_ultimo_nro_lic(string NRO_LICENCIA, int page, int pageSize)
        {
            return new T_GENM_LICENCIA_DA().prd_sel_pag_ultimo_nro_lic(NRO_LICENCIA, page, pageSize);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_consulta_licencia(int Id_Documento, string Id_TipoDocumento, string NumeroDocumento)
        {
            return new T_GENM_LICENCIA_DA().prd_consulta_licencia(Id_Documento, Id_TipoDocumento, NumeroDocumento);
        }

        public T_GENM_PERSONAL_AERONAUTICO PRD_MSELECT_DETAIL_LICENCIA(string xid_licencia)
        {
            return new T_GENM_LICENCIA_DA().PRD_MSELECT_DETAIL_LICENCIA(xid_licencia);
        }

        public List<T_GENM_REPORTE_LICENCIA> prd_reporte_data_licencia(int filtro)
        {
            return new T_GENM_LICENCIA_DA().prd_reporte_data_licencia(filtro);
        }
        public List<T_GENM_REPORTE_LICENCIA> prd_rpt_pilotos(string Id_Tipo_Licecnia, string str_fec_ini)
        {
            return new T_GENM_LICENCIA_DA().prd_rpt_pilotos(Id_Tipo_Licecnia, str_fec_ini);
        }
        public List<T_GENM_REPORTE_LICENCIA> prd_lista_personal(string In_Criterio)
        {
            return new T_GENM_LICENCIA_DA().prd_lista_personal(In_Criterio);
        }
        public List<T_GENM_REPORTE_LICENCIA> prd_lista_personal_nav(string In_Criterio)
        {
            return new T_GENM_LICENCIA_DA().prd_lista_personal_nav(In_Criterio);
        }

        public Dictionary<string, object> prd_Generate_Numero_Licencia(string XID_TIPO_LICENCIA)
        {
            return new T_GENM_LICENCIA_DA().prd_Generate_Numero_Licencia(XID_TIPO_LICENCIA);
        }
    }
}
