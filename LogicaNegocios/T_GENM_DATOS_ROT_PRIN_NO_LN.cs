using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_ROT_PRIN_NO_LN
    {
        public Dictionary<string, object> prd_delete_rp_no(T_GENM_DATOS_ROT_PRIN_NO o_T_GENM_DATOS_ROT_PRIN_NO)
        {
            return new T_GENM_DATOS_ROT_PRIN_NO_DA().prd_delete_rp_no(o_T_GENM_DATOS_ROT_PRIN_NO);
        }
    }
}
