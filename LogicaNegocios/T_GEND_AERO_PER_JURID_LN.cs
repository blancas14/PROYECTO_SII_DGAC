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
    public class T_GEND_AERO_PER_JURID_LN
    {
        
        public T_GEND_AERO_PER_JURID prd_det_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            return new T_GEND_AERO_PER_JURID_DA().prd_det_aero_per_jur(o_TGEND_AERO_PER_JURID);
        }
        public Dictionary<string, object> prd_inserta_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            return new T_GEND_AERO_PER_JURID_DA().prd_inserta_aero_per_jur(o_TGEND_AERO_PER_JURID);
        }
        public Dictionary<string, object> prd_actualiza_aero_per_jur(T_GEND_AERO_PER_JURID o_TGEND_AERO_PER_JURID)
        {
            return new T_GEND_AERO_PER_JURID_DA().prd_actualiza_aero_per_jur(o_TGEND_AERO_PER_JURID);
        }
        public List<T_GEND_AERO_PER_JURID> prd_empresas_x_aerodromo(string PersonaJuridica)
        {
            return new T_GEND_AERO_PER_JURID_DA().prd_empresas_x_aerodromo(PersonaJuridica);
        }
        public Dictionary<string, object> prd_inserta_aeroperjurid_xml(XElement xEleAeroPerJurid)
        {
            return new T_GEND_AERO_PER_JURID_DA().prd_inserta_aeroperjurid_xml(xEleAeroPerJurid);
        }
    }
}
