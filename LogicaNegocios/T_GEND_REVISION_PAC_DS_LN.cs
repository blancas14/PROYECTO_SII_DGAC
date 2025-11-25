using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_REVISION_PAC_DS_LN
    {
        public Dictionary<string, object> prd_insertar_rev_pac_ds(T_GENM_PAC_DS o_T_GENM_PAC_DS)
        {
            return new T_GEND_REVISION_PAC_DS_DA().prd_insertar_rev_pac_ds(o_T_GENM_PAC_DS);
        }
    }
}
