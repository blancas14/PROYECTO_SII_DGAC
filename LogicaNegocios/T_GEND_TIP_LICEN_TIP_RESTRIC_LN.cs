using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TIP_LICEN_TIP_RESTRIC_LN
    {
        public Dictionary<string, object> prd_inserta_gend_tip_habil_restriccion(T_GEND_TIP_LICEN_TIP_RESTRIC o_TMAE_TIP_LICEN_TIP_RESTRIC)
        {
            return new T_GEND_TIP_LICEN_TIP_RESTRIC_DA().prd_inserta_gend_tip_habil_restriccion(o_TMAE_TIP_LICEN_TIP_RESTRIC);
        }
    }
}
