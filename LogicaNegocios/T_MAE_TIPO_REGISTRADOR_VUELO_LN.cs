using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_REGISTRADOR_VUELO_LN
    {
        public List<T_MAE_TIPO_REGISTRADOR_VUELO> prd_select_tipo_reg_vuelo()
        {
            return new T_MAE_TIPO_REGISTRADOR_VUELO_DA().prd_select_tipo_reg_vuelo();
        }
    }
}
