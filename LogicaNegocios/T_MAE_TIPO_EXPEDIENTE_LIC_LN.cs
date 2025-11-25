using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_EXPEDIENTE_LIC_LN
    {
        public List<T_MAE_TIPO_EXPEDIENTE_LIC> prd_select_tipo_expediente_lic()
        {
            return new T_MAE_TIPO_EXPEDIENTE_LIC_DA().prd_select_tipo_expediente_lic();
        }
    }
}
