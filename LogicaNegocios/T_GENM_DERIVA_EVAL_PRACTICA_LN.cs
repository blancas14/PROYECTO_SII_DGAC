using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DERIVA_EVAL_PRACTICA_LN
    {
        public Dictionary<string, object> prd_inserta_derivacion_eval(T_GENM_DERIVA_EVAL_PRACTICA o_TGENM_DERIVA_EVAL_PRACTICA)
        {
            return new T_GENM_DERIVA_EVAL_PRACTICA_DA().prd_inserta_derivacion_eval(o_TGENM_DERIVA_EVAL_PRACTICA);
        }
    }
}
