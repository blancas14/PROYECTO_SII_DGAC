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
    public class T_GEND_AUTORIZACION_AMPLIACION_LN
    {
        public Dictionary<string, object> prd_inserta_auto_ampliacion(T_GEND_AUTORIZACION_AMPLIACION oAutorizacion)
        {
            return new T_GEND_AUTORIZACION_AMPLIACION_DA().prd_inserta_auto_ampliacion(oAutorizacion);
        }
        public List<T_GEND_AUTORIZACION_AMPLIACION> prd_select_auto_ampliacion(T_GEND_AUTORIZACION_AMPLIACION o_gend_autorizacion_ampliacion)
        {
            return new T_GEND_AUTORIZACION_AMPLIACION_DA().prd_select_auto_ampliacion(o_gend_autorizacion_ampliacion);
        }
    }

}
