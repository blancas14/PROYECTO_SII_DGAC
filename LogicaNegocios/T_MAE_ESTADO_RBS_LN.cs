using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_RBS_LN
    {
        public List<T_MAE_ESTADO_RBS> prd_get_estado_rbs()
        {
            return new T_MAE_ESTADO_RBS_DA().prd_get_estado_rbs();
        }
    }
}
