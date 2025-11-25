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
    public class T_GEND_EXPLOTADOR_SERVICIO_LN
    {
        public List<T_GEND_EXPLOTADOR_SERVICIO> prd_emp_exp_x_aerodromo(string Id_PersonaJuridica)
        {
            return new T_GEND_EXPLOTADOR_SERVICIO_DA().prd_emp_exp_x_aerodromo(Id_PersonaJuridica);
        }
        public Dictionary<string, object> prd_inserta_aero_explot_xml(XElement xEleAeroPerJurid)
        {
            return new T_GEND_EXPLOTADOR_SERVICIO_DA().prd_inserta_aero_explot_xml(xEleAeroPerJurid);
        }
        public Dictionary<string, object> prd_inserta_aero_explot_servi(T_GEND_EXPLOTADOR_SERVICIO o_TGEND_AERO_PER_JURID)
        {
            return new T_GEND_EXPLOTADOR_SERVICIO_DA().prd_inserta_aero_explot_servi(o_TGEND_AERO_PER_JURID);
        }
        public Dictionary<string, object> prd_act_aero_explot_servi(T_GEND_EXPLOTADOR_SERVICIO o_TGEND_AERO_PER_JURID)
        {
            return new T_GEND_EXPLOTADOR_SERVICIO_DA().prd_act_aero_explot_servi(o_TGEND_AERO_PER_JURID);
        }
    }
}
