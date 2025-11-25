using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ASIGNACION_LN
    {
        public List<T_MAE_TIPO_ASIGNACION> prd_select_tipo_asignacion()
        {
            return new T_MAE_TIPO_ASIGNACION_DA().prd_select_tipo_asignacion();
        }
    }
}
