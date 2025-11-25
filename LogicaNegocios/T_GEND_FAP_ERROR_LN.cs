using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FAP_ERROR_LN
    {
        public Dictionary<string, object> prd_inserta_fap_error(T_GEND_FAP_ERROR o_TGEND_FAP_ERROR)
        {
            return new T_GEND_FAP_ERROR_DA().prd_inserta_fap_error(o_TGEND_FAP_ERROR);
        }
    }
}
