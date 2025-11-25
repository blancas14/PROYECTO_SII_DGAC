using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_OPCION_CRITERIO_EVAL_LN
    {
        public List<T_GEND_OPCION_CRITERIO_EVAL> prd_Search_Opcion_Criterio_Eval(T_GEND_OPCION_CRITERIO_EVAL p_Gend_Opcion_Criterio_Eval)
        {
            return new T_GEND_OPCION_CRITERIO_EVAL_DA().prd_Search_Opcion_Criterio_Eval(p_Gend_Opcion_Criterio_Eval);
        }
    }
}
