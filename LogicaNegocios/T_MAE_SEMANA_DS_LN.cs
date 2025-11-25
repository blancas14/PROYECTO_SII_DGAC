using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SEMANA_DS_LN
    {
        public List<T_MAE_SEMANA_DS> prd_select_semana_ds()
        {
            return new T_MAE_SEMANA_DS_DA().prd_select_semana_ds();
        }
    }
}
