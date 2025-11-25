using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RESULTADO_EVAL_PER_LN
    {
        public T_GENM_RESULTADO_EVAL_PER prd_get_resultado_personal(T_GENM_RESULTADO_EVAL_PER o_Resultado)
        {
            return new T_GENM_RESULTADO_EVAL_PER_DA().prd_get_resultado_personal(o_Resultado);
        }
    }
}
