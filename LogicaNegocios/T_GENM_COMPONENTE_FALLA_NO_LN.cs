using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COMPONENTE_FALLA_NO_LN
    {
        public Dictionary<string, object> prd_delete_falla_no(T_GENM_COMPONENTE_FALLA_NO o_T_GENM_COMPONENTE_FALLA_NO)
        {
            return new T_GENM_COMPONENTE_FALLA_NO_DA().prd_delete_falla_no(o_T_GENM_COMPONENTE_FALLA_NO);
        }
    }
}
