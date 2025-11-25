using AccesoDatos;
using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;

namespace LogicaNegocios
{
    public class T_GEND_DIRECCION_COORDINACION_LN
    {
        public List<T_GEND_DIRECCION_COORDINACION> PRD_PAG_DIREC_COORDINACION_MTC(string ID_DIRECCION_DGAC, string ID_COORDINACION_TECNICA, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_PAG_DIREC_COORDINACION_MTC(ID_DIRECCION_DGAC, ID_COORDINACION_TECNICA, NumPag, CantRegxPag);
        }

        public List<T_GENM_RESPONSABLE_COORDI_TEC> LISTA_RESPONSABLE_JEFATURA(int ID_DIRECCION_MTC_RRHH, int ID_COORDINACION_TECNICA_RRHH)
        {
            return new T_GENM_RESPONSABLE_COORDI_TEC_DA().PRD_LISTA_JEFATURA_DGAC(ID_DIRECCION_MTC_RRHH, ID_COORDINACION_TECNICA_RRHH);
        }

        public StringBuilder PRD_LISTA_JEFATURA(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            StringBuilder CursosEspecialidad = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();

            List<T_GENM_RESPONSABLE_COORDI_TEC> l_GENM_RESPONSABLE_COORDI_TEC = new T_GENM_RESPONSABLE_COORDI_TEC_DA().PRD_LISTA_JEFATURA_DGAC(DataUtil.ObjectToInt32(XID_DIRECCION_MTC), DataUtil.ObjectToInt32(XID_COORDINACION_TECNICA));

            if (l_GENM_RESPONSABLE_COORDI_TEC.Count() > 0)
            {
                t_head.Append("<table  class='table table-responsive table-bordered'>");

                t_head.Append("<tr style='background-color:#E6E6E6;'>");
                t_head.Append("<td align='center'><b>FOTO</b></td>");
                t_head.Append("<td align='center'><b>NOMBRE</b></td>");
                t_head.Append("<td align='center'><b>SITUACIÓN</b></td>");
                t_head.Append("<td align='center'></td>");
                t_head.Append("</tr>");

                string value = "";
                foreach (T_GENM_RESPONSABLE_COORDI_TEC item in l_GENM_RESPONSABLE_COORDI_TEC)
                {
                    t_body.Append("<tr>");
                    t_body.Append("<td><div title='Foto institucional'><img class='customer-photo' src='data:image/png;base64," + item.ARCHIVO_FOTO + "'</div></td>");
                    t_body.Append("<td>"+item.FULL_NAME_TRABAJADOR+"</td>");
                    t_body.Append("<td>" + item.CONDICION_JEFATURA + "</td>");
                    t_body.Append("<td>");

                    value = "onclick=|EliminaResponsabilidad('"+item.XID_TRABAJADOR+"');|";
                    value = value.Replace('|', '"');

                    t_body.Append("<div><button title='Quitar Responsabilidad' " + value + " class='btn btn-danger btn-sm'><span class='glyphicon  glyphicon-trash'></span></button></div>");
                    t_body.Append("</td>");
                    t_body.Append("</tr>");
                }
                t_footer.Append("</table>");

                CursosEspecialidad.Append(t_head.ToString());
                CursosEspecialidad.Append(t_body.ToString());
                CursosEspecialidad.Append(t_footer.ToString());
            }
            else
            {
                CursosEspecialidad.Append("No existe registro de personas responsable para el area");
            }

            return CursosEspecialidad;
        }

        public List<T_GENM_TRABAJADOR> PRD_GET_COLABORADOR(string XID_DIRECCION_COORDINACION, string NOMBRE_TRABAJADOR)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_GET_COLABORADOR(XID_DIRECCION_COORDINACION, NOMBRE_TRABAJADOR);
        }

        public Dictionary<string, object> PRD_INSERT_JEFATURA(T_GENM_RESPONSABLE_COORDI_TEC obj_GENM_RESPONSABLE_COORDI_TEC)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_INSERT_JEFATURA(obj_GENM_RESPONSABLE_COORDI_TEC);
        }

        public Dictionary<string, object> PRD_REMOVE_CARGO_JEFATURA(T_GENM_RESPONSABLE_COORDI_TEC o_GENM_RESPONSABLE_COORDI_TEC)
        {
            return new T_GEND_DIRECCION_COORDINACION_DA().PRD_REMOVE_CARGO_JEFATURA(o_GENM_RESPONSABLE_COORDI_TEC);
        }

        public StringBuilder PRD_PAG_COLABORA_DIRCORD_TEC(string XID_DIRECCION_COORDINACION)
        {
            StringBuilder Colaboradores = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();

            //Excluimos al Jefe del Area
            List<T_GENM_TRABAJADOR> l_GENM_COLABORADORES = new T_GEND_DIRECCION_COORDINACION_DA().PRD_PAG_COLABORA_DIRCORD_TEC(XID_DIRECCION_COORDINACION).Where(p=>p.FLG_ESTADO == true && p.XID_TRABAJADOR!=VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR.ToString()).ToList();

            if (l_GENM_COLABORADORES.Count() > 0)
            {

                t_head.Append("<div class='row'>");
                t_head.Append("<div class='col-md-12'>");
                t_head.Append("<p class='text-right'>");
                t_head.Append("<span class='text-primary'>Se encontraron " + l_GENM_COLABORADORES.Count().ToString() + " colaboradores</span>");
                t_head.Append("</p>");
                t_head.Append("</div>");
                t_head.Append("</div>");

                t_head.Append("<div class='table-wrapper-scroll-y'>");

                

                t_head.Append("<table  class='table table-responsive table-bordered '>");

                t_head.Append("<tr style='background-color:#E6E6E6;'>");
                t_head.Append("<td align='center'><b>FOTO</b></td>");
                t_head.Append("<td align='center'><b>NOMBRE</b></td>");
                t_head.Append("<td align='center'><b>ESPECIALIDAD</b></td>");
                t_head.Append("</tr>");

                foreach (T_GENM_TRABAJADOR item in l_GENM_COLABORADORES)
                {
                    t_body.Append("<tr>");
                    t_body.Append("<td><div title='Foto institucional'><img class='customer-photo' src='data:image/png;base64," + item.ARCHIVO_FOTO + "'</div></td>");
                    //t_body.Append("<td>" + item.NOMBRE_COMPLETO + "</td>");
                    t_body.Append("<td><a style='cursor:pointer;' href='#' data-url='/Main/CursosColaborador?XID_TRABAJADOR=" + item.XID_TRABAJADOR + "' title='VER SU CAPACITACIÓN / ESPECIALIZACIÓN' class='modalMTC text-primary'>"+item.NOMBRE_COMPLETO+"</a></td>");
                    t_body.Append("<td>" + item.ESPECIALIDAD + "</td>");
                    t_body.Append("</tr>");
                }
                t_footer.Append("</table>");
                t_footer.Append("</div><p></p>");

                t_footer.Append("<div class='' >");
                t_footer.Append("<div class='col-md-12' align='center'>");
                t_footer.Append("<a href='/Main/ReporteCapacitacion?XID_DIRECCION_MTC_RRHH=" + l_GENM_COLABORADORES.First().XID_DIRECCION_MTC_RRHH + "&XID_COORDINACION_TECNICA_RRHH=" + l_GENM_COLABORADORES.First().XID_COORDINACION_TECNICA_RRHH + "' role='button' class='btn btn-sm btn-default'><span class='fa fa-file-excel-o'></span>&nbsp;Ver sus Capacitaciones</a>");
                t_footer.Append("</div>");
                t_footer.Append("</div>");

                Colaboradores.Append(t_head.ToString());
                Colaboradores.Append(t_body.ToString());
                Colaboradores.Append(t_footer.ToString());
            }
            else
            {
                Colaboradores.Append("No tienes ningun colaborador");
            }

            return Colaboradores;
        }
    }
}
