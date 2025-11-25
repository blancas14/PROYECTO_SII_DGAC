using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DATOS_UTIL_AERO_INTE_PA_LN
    {
        public Dictionary<string, object> prd_insert_gend_dat_util_int(T_GEND_DATOS_UTIL_AERO_INTE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GEND_DATOS_UTIL_AERO_INTE_PA_DA().prd_insert_gend_dat_util_int(o_TGEND_AERONAVEPABANDEJA);
        }
        public string prd_select_gend_dat_util_int(T_GEND_DATOS_UTIL_AERO_INTE_PA o_T_GEND_DATOS_UTIL_AERO_INTE_PA)
        {
            return new T_GEND_DATOS_UTIL_AERO_INTE_PA_DA().prd_select_gend_dat_util_int(o_T_GEND_DATOS_UTIL_AERO_INTE_PA);
        }
    }
}
