using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EVAL_FORMATO_PER_LN
    {
        public T_GEND_EVAL_FORMATO_PER prd_get_formato_personal(T_GEND_EVAL_FORMATO_PER o_Informe)
        {
            return new T_GEND_EVAL_FORMATO_PER_DA().prd_get_formato_personal(o_Informe);
        }        
    }
}
