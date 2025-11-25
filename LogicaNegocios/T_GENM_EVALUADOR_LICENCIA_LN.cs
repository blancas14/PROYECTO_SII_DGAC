using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVALUADOR_LICENCIA_LN
    {
        public List<T_GENM_EVALUADOR_LICENCIA> prd_lista_evaluador_licencia(string Index)
        {
            return new T_GENM_EVALUADOR_LICENCIA_DA().prd_lista_evaluador_licencia(Index);
        }
    }
}
