using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_PLAN_MEDICO_LN
    {
        public List<T_MAE_ESTADO_PLAN_MEDICO> prd_get_estado_plan_medico()
        {
            return new T_MAE_ESTADO_PLAN_MEDICO_DA().prd_get_estado_plan_medico();
        }
    }
}
