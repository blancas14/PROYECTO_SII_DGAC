using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_SUSTENTO_LN
    {
        public List<T_MAE_TIPO_SUSTENTO> prd_select_tipo_sustento_ds()
        {
            return new T_MAE_TIPO_SUSTENTO_DA().prd_select_tipo_sustento_ds();
        }
    }
}
