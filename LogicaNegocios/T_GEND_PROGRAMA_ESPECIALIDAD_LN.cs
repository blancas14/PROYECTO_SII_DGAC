using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GEND_PROGRAMA_ESPECIALIDAD_LN
    {
        public StringBuilder PRD_MSELECT_DPROG_ESPECIALIDAD(string XID_DIRECCION_COORDINACION)
        {
            StringBuilder CursosEspecialidad = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();
            string value = ""; 


            List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD=  new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_MSELECT_DPROG_ESPECIALIDAD(XID_DIRECCION_COORDINACION);

            if (l_GEND_PROGRAMA_ESPECIALIDAD.Count()>0)
            {
                t_head.Append("<table border=0 style='width:100%;'>");
                foreach (T_GEND_PROGRAMA_ESPECIALIDAD item in l_GEND_PROGRAMA_ESPECIALIDAD)
                {
                    t_body.Append("<tr>");
                    value = "<input style=|cursor:pointer;| name=|RbtnCursos| type=|radio| value='"+item.XID_DPROGRAMA_ESPECIALIDAD+"' onclick=|CargaTemario('"+item.XID_DPROGRAMA_ESPECIALIDAD+"')|>";
                    value = "<td><label>" + value.Replace('|', '"') + "&nbsp;&nbsp;" + item.NOMBRE_ESPECIALIDAD + "</label></td>";
                    t_body.Append(value);
                    t_body.Append("</tr>");    
                }
                t_footer.Append("</table>");

                CursosEspecialidad.Append(t_head.ToString());
                CursosEspecialidad.Append(t_body.ToString());
                CursosEspecialidad.Append(t_footer.ToString());
            }
            else
            {
                CursosEspecialidad.Append("No existe cursos vigentes en el programa");
            }

            return CursosEspecialidad;
        }

        public List<T_GEND_PROGRAMA_ESPECIALIDAD> PRD_SEL_PAG_DPROG_ESPECIALIDAD(string XID_DIRECCION_COORDINACION)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_MSELECT_DPROG_ESPECIALIDAD(XID_DIRECCION_COORDINACION);
        }

        public T_GEND_PROGRAMA_ESPECIALIDAD PRD_DETAIL_CURSO_ESPC(T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_DETAIL_CURSO_ESPC(o_GEND_PROGRAMA_ESPECIALIDAD);
        }

        public Dictionary<string, object> PRD_INSERT_DPROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_INSERT_DPROG_ESPECIALIDAD(o_TGEND_PROGRAMA_ESPECIALIDAD);
        }
        public Dictionary<string, object> PRD_UPDATE_DPROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_UPDATE_DPROG_ESPECIALIDAD(o_TGEND_PROGRAMA_ESPECIALIDAD);
        }

        public StringBuilder PRD_MSELECT_DPROG_TEMARIO(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            StringBuilder Temario = new StringBuilder();

            StringBuilder t_head = new StringBuilder();
            StringBuilder t_body = new StringBuilder();
            StringBuilder t_footer = new StringBuilder();

            T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
            o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
            o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_DETAIL_CURSO_ESPC(o_GEND_PROGRAMA_ESPECIALIDAD);

            if (o_GEND_PROGRAMA_ESPECIALIDAD!=null)
            {
                t_head.Append("<div class='col-md-12'>");
                t_head.Append("<div class='form-group'>");
                t_head.Append("<label class='col-md-2 col-sm-4'>Dirigido a:</label>");
                t_head.Append("<div class='col-md-9 col-sm-8'>");
                t_head.Append(o_GEND_PROGRAMA_ESPECIALIDAD.CONTENIDO_DIRIGIDO.Trim());
                t_head.Append("</div>");
                t_head.Append("</div>");
                t_head.Append("</div>");

                t_head.Append("<div class='col-md-12'>");
                t_head.Append("<div class='form-group'>");
                t_head.Append("<label class='col-md-2 col-sm-4'>Especialidad:</label>");
                t_head.Append("<div class='col-md-9 col-sm-8'>");
                t_head.Append(o_GEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD.Trim());
                t_head.Append("</div>");
                t_head.Append("</div>");
                t_head.Append("</div>");

                t_head.Append("<div class='col-md-12'>");
                t_head.Append("<div class='form-group'>");
                t_head.Append("<label class='col-md-2 col-sm-4'>Objetivo:</label>");
                t_head.Append("<div class='col-md-9 col-sm-8'>");
                t_head.Append(o_GEND_PROGRAMA_ESPECIALIDAD.OBJETIVO_ESPECIALIDAD.Trim());
                t_head.Append("</div>");
                t_head.Append("</div>");
                t_head.Append("</div>");

                t_head.Append("<div class='col-md-12'>");
                t_head.Append("<div class='form-group'>");
                t_head.Append("<label class='col-md-2 col-sm-4'>Frecuencia:</label>");
                t_head.Append("<div class='col-md-9 col-sm-8'>");
                t_head.Append(o_GEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA.ToString()+"&nbsp; Meses");
                t_head.Append("</div>");
                t_head.Append("</div>");
                t_head.Append("</div>");
                                    


                t_head.Append("<table border=0 style='width:100%;'>");
               
                t_footer.Append("</table>");

                Temario.Append(t_head.ToString());
                Temario.Append(t_body.ToString());
                Temario.Append(t_footer.ToString());
            }
            else
            {
                Temario.Append("No existe Temario para el Curso");
            }

            return Temario;
        }

        public Dictionary<string, object> PRD_REMOVE_PROG_ESPECIALIDAD(T_GEND_PROGRAMA_ESPECIALIDAD o_TGEND_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_REMOVE_PROG_ESPECIALIDAD(o_TGEND_PROGRAMA_ESPECIALIDAD);
        }

        public List<T_GEND_PROGRAMA_ESPECIALIDAD> PRD_VIEW_PROG_ESPEC_TRABAJADOR(string XID_TRABAJADOR)
        {
            //SEMAFORIZAMOS LA ESPECIALIDAD
            List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Result = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
            T_GEND_PROGRAMA_ESPECIALIDAD obj = null;
            List<T_GEND_PROGRAMA_ESPECIALIDAD> l_Especialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_DA().PRD_VIEW_PROG_ESPEC_TRABAJADOR(XID_TRABAJADOR);

            if (l_Especialidad.Count > 0)
            {
                foreach (T_GEND_PROGRAMA_ESPECIALIDAD item in l_Especialidad)
                {
                    if(item!=null)
                    {
                        obj = new T_GEND_PROGRAMA_ESPECIALIDAD();
                        obj.XID_DPROGRAMA_ESPECIALIDAD = item.XID_DPROGRAMA_ESPECIALIDAD;
                        obj.ID_DPROGRAMA_ESPECIALIDAD = item.ID_DPROGRAMA_ESPECIALIDAD;
                        obj.NOMBRE_ESPECIALIDAD = item.NOMBRE_ESPECIALIDAD;
                        obj.FRECUENCIA = item.FRECUENCIA;
                        obj.FLG_REQUISITO = item.FLG_REQUISITO;
                        obj.ID_CAPACITACION_PERSONAL = item.ID_CAPACITACION_PERSONAL;
                        obj.XID_CAPACITACION_PERSONAL = item.XID_CAPACITACION_PERSONAL;
                        obj.STR_FEC_CAPACITACION = item.STR_FEC_CAPACITACION;
                        obj.STR_FEC_VIGENCIA_CAPACITACION = item.STR_FEC_VIGENCIA_CAPACITACION;
                        obj.STR_FEC_ALERTA = item.STR_FEC_ALERTA;
                    }
                    
                    try
                    {
                        if (obj.FLG_REQUISITO)
                            if (obj.ID_CAPACITACION_PERSONAL > 0)
                                obj.SEMAFORO = AnalizaSemaforo(obj);
                            else
                                obj.SEMAFORO = "#ec3f51"; //ROJO
                        else
                            if (obj.ID_CAPACITACION_PERSONAL == 0)
                                obj.SEMAFORO = "White"; //BLANCO
                            else
                                obj.SEMAFORO = AnalizaSemaforo(obj);
                    }
                    catch (Exception)
                    {
                        obj.SEMAFORO = "White"; //BLANCO
                    }

                    l_Result.Add(obj);
                }
            }
            
            return l_Result;
        }

        private string AnalizaSemaforo(T_GEND_PROGRAMA_ESPECIALIDAD obj_Especialidad)
        {
            string semaforo = "";
            
            try 
	        {
                DateTime fec_Capacitacion = Convert.ToDateTime(obj_Especialidad.STR_FEC_CAPACITACION);
                DateTime fec_Vigencia = Convert.ToDateTime(obj_Especialidad.STR_FEC_VIGENCIA_CAPACITACION);
                DateTime fec_Alerta = Convert.ToDateTime(obj_Especialidad.STR_FEC_ALERTA);

                if (!obj_Especialidad.FLG_REQUISITO && obj_Especialidad.ID_CAPACITACION_PERSONAL > 0 && fec_Vigencia < DateTime.Now)
                    semaforo = "White";    //BLANCO
                else
                {
                    if (DateTime.Now >= fec_Capacitacion && DateTime.Now < fec_Alerta)
                        semaforo = "#95cd95"; //VERDE
                    else if (DateTime.Now >= fec_Alerta && DateTime.Now < fec_Vigencia)
                        semaforo = "#ee9851"; //NARANJA
                    else if (DateTime.Now >= fec_Vigencia)
                        semaforo = "#ec3f51"; //ROJO
                }

                
	        }
	        catch (Exception)
	        {
		        semaforo = "White"; //BLANCO
	        }

            return semaforo;
        }
    }
}
