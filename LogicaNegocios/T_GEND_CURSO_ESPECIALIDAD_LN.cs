using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_CURSO_ESPECIALIDAD_LN
    {
        public Dictionary<string, object> PRD_INSERT_TEMARIO_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            return new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_INSERT_TEMARIO_CURSO(o_TGEND_CURSO_ESPECIALIDAD);
        }
        public Dictionary<string, object> PRD_UPDATE_TEMARIO_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            return new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_UPDATE_TEMARIO_CURSO(o_TGEND_CURSO_ESPECIALIDAD);
        }
        public Dictionary<string, object> PRD_DELETE_TEMA_CURSO(T_GEND_CURSO_ESPECIALIDAD o_TGEND_CURSO_ESPECIALIDAD)
        {
            return new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_DELETE_TEMA_CURSO(o_TGEND_CURSO_ESPECIALIDAD);
        }
        public T_GEND_CURSO_ESPECIALIDAD PRD_MSELECT_TEMA_CURSO(string XID_CURSO_ESPECIALIDAD)
        {
            return new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_MSELECT_TEMA_CURSO(XID_CURSO_ESPECIALIDAD);
        }
        public List<T_GEND_CURSO_ESPECIALIDAD> PRD_DETAIL_TEMARIO_CURSO(string XID_CURSO_ESPECIALIDAD)
        {
            return new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_DETAIL_TEMARIO_CURSO(XID_CURSO_ESPECIALIDAD);
        }

        public StringBuilder PRD_MSELECT_DETAIL_TEMARIO(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            StringBuilder String_Detail = new StringBuilder();
            List<T_GEND_CURSO_ESPECIALIDAD> LGEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD_DA().PRD_DETAIL_TEMARIO_CURSO(XID_DPROGRAMA_ESPECIALIDAD);
            
            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();
            string value = "";
            if (LGEND_CURSO_ESPECIALIDAD.Count() > 0)
            {
                t_head.Append("<table class='table table-condensed table-hover' style='width:100%;'>");

                t_body.Append("<tr>");
                t_body.Append("<th class='text-center'>Item</th>");
                t_body.Append("<th class='text-center'>Programa del Curso</th>");
                t_body.Append("<th class='text-center'>Temario/Referencia</th>");
                t_body.Append("<th class='text-center'>Tema</th>");
                t_body.Append("</tr>");

                foreach (T_GEND_CURSO_ESPECIALIDAD item in LGEND_CURSO_ESPECIALIDAD)
                {
                    t_body.Append("<tr>");
                    value = "<input style=|cursor:pointer;| name=|RbtnTemario| type=|radio| value='" + item.XID_CURSO_ESPECIALIDAD + "' onclick=|SelectTemario('" + item.XID_CURSO_ESPECIALIDAD + "')|>";
                    t_body.Append("<td>"+value.Replace('|','"')+"</td>");
                    t_body.Append("<td>" + item.DESCRIPCION + "</td>");
                    t_body.Append("<td><p>" + item.TEMARIO.Replace("\n","<br>") + "</p></td>");
                    t_body.Append("<td><span style='background-color: "+item.COLOR+";' class='badge'>&nbsp;</span></td>");
                    t_body.Append("</tr>");
                }

                t_footer.Append("</table>");

                String_Detail.Append(t_head.ToString());
                String_Detail.Append(t_body.ToString());
                String_Detail.Append(t_footer.ToString());
            }
            else
            {
                String_Detail.Append("<div class='alert alert-info'><p>");
                String_Detail.Append("No existe temas vigentes para la especialidad");
                String_Detail.Append("</p></div>");
            }


            return String_Detail;
        }
    }
}
