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
    public class T_GEND_COORD_TEC_ESPECIALIDAD_LN
    {
        public T_GEND_COORD_TEC_ESPECIALIDAD PRD_MSELECT_COORDITEC_ESPEC(string XID_DIRECCION_COORDINACION)
        {
            return new T_GEND_COORD_TEC_ESPECIALIDAD_DA().PRD_MSELECT_COORDITEC_ESPEC(XID_DIRECCION_COORDINACION);
        }
        public Dictionary<string, object> PRD_INSERT_ESPECIALIDAD(T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD, XElement xEleEspecialidad)
        {
            return new T_GEND_COORD_TEC_ESPECIALIDAD_DA().PRD_INSERT_ESPECIALIDAD(o_GEND_COORD_TEC_ESPECIALIDAD, xEleEspecialidad);
        }

        public List<T_GEND_COORD_TEC_ESPECIALIDAD> PRD_PAG_ESPEC_DISP_ASOC(string XID_DPROGRAMA_CAPACITACION)
        {
            return new T_GEND_COORD_TEC_ESPECIALIDAD_DA().PRD_PAG_ESPEC_DISP_ASOC(XID_DPROGRAMA_CAPACITACION);
        }
        public StringBuilder PRD_PAG_CONFIG_PROG_ESPEC(string XID_DPROGRAMA_CAPACITACION)
        {
            StringBuilder Str_Especialidad = new StringBuilder();

             List<T_MAE_ESPECIALIDAD> l_MAE_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD_DA().PRD_PAG_CONFIG_PROG_ESPEC(XID_DPROGRAMA_CAPACITACION);
            
            if(l_MAE_ESPECIALIDAD.Count>0)
            {
                Str_Especialidad.Append("<ol>");
                foreach (T_MAE_ESPECIALIDAD item in l_MAE_ESPECIALIDAD)
                {
                    Str_Especialidad.Append("<li>"+item.DESCRIPCION+"</li>");
                }
                Str_Especialidad.Append("</ol>");
            }
            else
            {
                Str_Especialidad.Append("<div class='alert alert-info'>");
                Str_Especialidad.Append("<p>");
                Str_Especialidad.Append("No existe funciones asociadas al curso");
                Str_Especialidad.Append("</p>");
                Str_Especialidad.Append("</div>");
            }

             return Str_Especialidad;
        }

        public Dictionary<string, object> PRD_INSERT_CONFIG_PRG_ESPEC(T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD, XElement In_xEleCoord_Tec_Espc)
        {
            return new T_GEND_COORD_TEC_ESPECIALIDAD_DA().PRD_INSERT_CONFIG_PRG_ESPEC(o_GEND_PROGRAMA_ESPECIALIDAD, In_xEleCoord_Tec_Espc);
        }

    }
}
