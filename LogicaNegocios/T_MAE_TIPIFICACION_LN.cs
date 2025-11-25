using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPIFICACION_LN
    {
        public List<T_MAE_TIPIFICACION> prd_select_tipificacion()
        {
            return new T_MAE_TIPIFICACION_DA().prd_select_tipificacion();
        }
    }
}
