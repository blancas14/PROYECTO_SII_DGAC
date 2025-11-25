using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_SERVICIO_SERV_LN
    {
        public List<T_MAE_TIPO_SERVICIO_SERV> prd_select_tipo_servicio_serv()
        {
            return new T_MAE_TIPO_SERVICIO_SERV_DA().prd_select_tipo_servicio_serv();
        }
    }
}
