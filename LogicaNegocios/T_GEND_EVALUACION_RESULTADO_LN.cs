using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EVALUACION_RESULTADO_LN
    {
        public List<T_GEND_EVALUACION_RESULTADO> prd_lista_evaluacion_resultado(string Index)
        {
            return new T_GEND_EVALUACION_RESULTADO_DA().prd_lista_evaluacion_resultado(Index);
        }
    }
}
