using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_INDICADOR_RBS_LN
    {
        public List<T_MAE_INDICADOR_RBS> prd_select_indicador_rbs(string Index)
        {
            return new T_MAE_INDICADOR_RBS_DA().prd_select_indicador_rbs(Index);
        }
    }
}
