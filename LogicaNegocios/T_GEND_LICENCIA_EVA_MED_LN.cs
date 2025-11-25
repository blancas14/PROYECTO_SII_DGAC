using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_LICENCIA_EVA_MED_LN
    {
        public Dictionary<string, object> prd_inserta_licen_eval_med(T_GEND_LICENCIA_EVA_MED o_TGEND_LICENCIA_EVA_MED)
        {
            return new T_GEND_LICENCIA_EVA_MED_DA().prd_inserta_licen_eval_med(o_TGEND_LICENCIA_EVA_MED);
        }
        public Dictionary<string, object> prd_inserta_licen_pandemia(T_GEND_LICENCIA_EVA_MED o_TGEND_LICENCIA_EVA_MED)
        {
            return new T_GEND_LICENCIA_EVA_MED_DA().prd_inserta_licen_pandemia(o_TGEND_LICENCIA_EVA_MED);
        }
    }
}
