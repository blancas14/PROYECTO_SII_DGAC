using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_COMPO_CORRECTIVA_NO_LN
    {
        public Dictionary<string, object> prd_delete_correctiva_no(T_GEND_COMPO_CORRECTIVA_NO o_T_GEND_COMPO_CORRECTIVA_NO)
        {
            return new T_GEND_COMPO_CORRECTIVA_NO_DA().prd_delete_correctiva_no(o_T_GEND_COMPO_CORRECTIVA_NO);
        }
    }
}
