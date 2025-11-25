using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TITULARIDAD_LN
    {
        public List<T_MAE_TITULARIDAD> prd_select_titularidad()
        {
            return new T_MAE_TITULARIDAD_DA().prd_select_titularidad();
        }
    }
}
