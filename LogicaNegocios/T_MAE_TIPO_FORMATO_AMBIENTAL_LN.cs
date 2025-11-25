using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_FORMATO_AMBIENTAL_LN
    {
        public List<T_MAE_TIPO_FORMATO_AMBIENTAL> prd_get_tipo_formato()
        {
            return new T_MAE_TIPO_FORMATO_AMBIENTAL_DA().prd_get_tipo_formato();
        }
    }
}
