using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CIERRE_PV_LN
    {
        public Dictionary<string, object> prd_inserta_fecha_cierre(T_MAE_CIERRE_PV o_Cierre)
        {
            return new T_MAE_CIERRE_PV_DA().prd_inserta_fecha_cierre(o_Cierre);
        }
    }
}
