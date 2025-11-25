using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SITUACION_NOTIFICACION_LN
    {
        public List<T_MAE_SITUACION_NOTIFICACION> prd_select_situ_bandeja_rai()
        {
            return new T_MAE_SITUACION_NOTIFICACION_DA().prd_select_situ_bandeja_rai();
        }
    }
}
