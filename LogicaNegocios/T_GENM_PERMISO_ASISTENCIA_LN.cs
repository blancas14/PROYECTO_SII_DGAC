using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERMISO_ASISTENCIA_LN
    {
        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA s_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_pagina_permiso_asistencia(s_Genm_Responsable_Asistencia);
        }

        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_mis_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA s_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_pagina_mis_permiso_asistencia(s_Genm_Responsable_Asistencia);
        }

        public List<T_GENM_PERMISO_ASISTENCIA> prd_pagina_bandeja_autoriza(T_GENM_PERMISO_ASISTENCIA s_Genm_Responsable_Asistencia, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_pagina_bandeja_autoriza(s_Genm_Responsable_Asistencia, NumPag, CantRegxPag);
        }

        public T_GENM_PERMISO_ASISTENCIA prd_obtener_permiso_asistencia(int ID_RESPONSABLE_ASISTENCIA)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_obtener_permiso_asistencia(ID_RESPONSABLE_ASISTENCIA);
        }

        public int prd_obtener_saldo_dias(int ID_TRABAJADOR)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_obtener_saldo_dias(ID_TRABAJADOR);
        }

        public Dictionary<string, object> prd_inserta_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_inserta_permiso_asistencia(o_Genm_Responsable_Asistencia);
        }

        public Dictionary<string, object> prd_modifica_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_modifica_permiso_asistencia(o_Genm_Responsable_Asistencia);
        }

        public Dictionary<string, object> prd_cancelar_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_cancelar_permiso_asistencia(o_Genm_Responsable_Asistencia);
        }

        public Dictionary<string, object> prd_confirmar_permiso_asistencia(T_GENM_PERMISO_ASISTENCIA o_Genm_Responsable_Asistencia)
        {
            return new T_GENM_PERMISO_ASISTENCIA_DA().prd_confirmar_permiso_asistencia(o_Genm_Responsable_Asistencia);
        }

        /*INFORMACION DEL PANEL PRINCIPAL*/
        public StringBuilder PRD_PANNEL_VACACIONES_MAIN(int ID_TRABAJADOR = 0)
        {
            StringBuilder t_Result = new StringBuilder();

            int Can_DIas = new T_GENM_PERMISO_ASISTENCIA_DA().prd_obtener_saldo_dias(ID_TRABAJADOR);
            List<T_GENM_PERMISO_ASISTENCIA> l_GENM_PERMISO_ASISTENCIA = new T_GENM_PERMISO_ASISTENCIA_DA().PRD_VACACIONES_MAIN(ID_TRABAJADOR);
            t_Result.Append("<div class='col-md-12'>");
            t_Result.Append("<p class='text-primary' align='center'><b>Informacion del presente año ("+System.DateTime.Now.Year.ToString()+")</b></p>");

            t_Result.Append("</div>");
            t_Result.Append("<div class='col-md-3' align='center'>");
            t_Result.Append("<span style='font-size:3.5em;' class='text-default'>"+Can_DIas.ToString()+"</span><br><span>Dias restantes</span>");
            t_Result.Append("<p><br></p>");
            t_Result.Append("</div>");
            t_Result.Append("<div class='col-md-9' >");
            t_Result.Append("<table class='table table-bordered table_condensed'>");
            t_Result.Append("<tr style='background-color:#ECECEC;'>");
            t_Result.Append("<td align='center'><b>DESDE</b></td>");
            t_Result.Append("<td align='center'><b>HASTA</b></td>");
            t_Result.Append("<td align='center'><b>AUTORIZADO POR?</b></td>");
            t_Result.Append("</tr>");
            if (l_GENM_PERMISO_ASISTENCIA.Count>0)
            {
                foreach (T_GENM_PERMISO_ASISTENCIA item in l_GENM_PERMISO_ASISTENCIA)
                {
                    t_Result.Append("<tr>");
                    t_Result.Append("<td>" + item.XFECHA_INICIO + "</td>");
                    t_Result.Append("<td>" + item.XFECHA_FINAL + "</td>");
                    t_Result.Append("<td>" + item.RESPONSABLE_ASISTENCIA + "</td>");
                    t_Result.Append("</tr>");
                }
            }
            else
            {
                t_Result.Append("<tr>");
                t_Result.Append("<td colspan='3' align='center'>Sin registros</td>");
                t_Result.Append("</tr>");
            }
            
            t_Result.Append("</table >");
            t_Result.Append("</div>");

            if (l_GENM_PERMISO_ASISTENCIA.Count > 0)
            {
                t_Result.Append("<p></p>");
                t_Result.Append("<div class='col-md-12' align='center'>");
                t_Result.Append("<a href='/PermisosAsistencia/Index' role='button' class='btn btn-default btn-sm'><span class='fa fa-search'></span>&nbsp;VER MIS SOLICITUDES</a>");
                t_Result.Append("</div>");
            }

            return t_Result;
        }

    }
}
