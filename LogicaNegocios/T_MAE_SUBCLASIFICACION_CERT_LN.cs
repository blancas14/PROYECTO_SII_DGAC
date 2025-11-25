using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SUBCLASIFICACION_CERT_LN
    {
        public List<T_MAE_SUBCLASIFICACION_CERT> prd_select_subclasificacion(string giro)
        {
            return new T_MAE_SUBCLASIFICACION_CERT_DA().prd_select_subclasificacion(giro);
        }
    }
}
