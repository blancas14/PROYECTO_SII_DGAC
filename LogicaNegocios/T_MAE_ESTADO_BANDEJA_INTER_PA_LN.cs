using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_BANDEJA_INTER_PA_LN
    {
        public List<T_MAE_ESTADO_BANDEJA_INTER_PA> prd_select_est_bandeja_inter_pa()
        {
            return new T_MAE_ESTADO_BANDEJA_INTER_PA_DA().prd_select_est_bandeja_inter_pa();
        }
    }
}
