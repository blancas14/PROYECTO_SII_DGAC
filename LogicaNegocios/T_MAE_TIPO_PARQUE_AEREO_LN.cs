using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PARQUE_AEREO_LN
    {
        public List<T_MAE_TIPO_PARQUE_AEREO > prd_select_tipo_pa()
        {
            return new T_MAE_TIPO_PARQUE_AEREO_DA().prd_select_tipo_pa();
        }
    }
}
