using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FASE_CERTIFICACION_LN
    {
        public List<T_MAE_FASE_CERTIFICACION> prd_Lista_FaseCertificacion()
        {
            return new T_MAE_FASE_CERTIFICACION_DA().prd_Lista_FaseCertificacion();
        }

    }
}
