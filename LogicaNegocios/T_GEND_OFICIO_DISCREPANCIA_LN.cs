using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_OFICIO_DISCREPANCIA_LN
    {
        public Dictionary<string, object> prd_inserta_ofi_discrep(T_GEND_OFICIO_DISCREPANCIA o_TGEND_OFICIO_DISCREPANCIA)
        {
            return new T_GEND_OFICIO_DISCREPANCIA_DA().prd_inserta_ofi_discrep(o_TGEND_OFICIO_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_actualiza_ofi_discrep(T_GEND_OFICIO_DISCREPANCIA o_TGEND_OFICIO_DISCREPANCIA)
        {
            return new T_GEND_OFICIO_DISCREPANCIA_DA().prd_actualiza_ofi_discrep(o_TGEND_OFICIO_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_inserta_ofi_discrep_avsec(T_GEND_OFICIO_DISCREPANCIA o_TGEND_OFICIO_DISCREPANCIA)
        {
            return new T_GEND_OFICIO_DISCREPANCIA_DA().prd_inserta_ofi_discrep_avsec(o_TGEND_OFICIO_DISCREPANCIA);
        }
    }
}
