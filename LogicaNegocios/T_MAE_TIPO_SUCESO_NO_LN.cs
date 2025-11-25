using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_SUCESO_NO_LN
    {
        public List<T_MAE_TIPO_SUCESO_NO> prd_listar_tipo_suceso()
        {
            return new T_MAE_TIPO_SUCESO_NO_DA().prd_listar_tipo_suceso();
        }
    }
}
