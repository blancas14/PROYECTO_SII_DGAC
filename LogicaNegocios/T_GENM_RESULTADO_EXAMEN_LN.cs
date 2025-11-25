using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RESULTADO_EXAMEN_LN
    {
        public Dictionary<string, object> prd_inserta_resultado_exam(T_GENM_RESULTADO_EXAMEN o_T_GENM_RESULTADO_EXAMEN)
        {
            return new T_GENM_RESULTADO_EXAMEN_DA().prd_inserta_resultado_exam(o_T_GENM_RESULTADO_EXAMEN);
        }
    }
}
