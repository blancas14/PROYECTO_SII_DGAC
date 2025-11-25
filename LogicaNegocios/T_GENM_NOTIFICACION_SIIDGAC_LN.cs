using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIFICACION_SIIDGAC_LN
    {
        public T_GENM_NOTIFICACION_SIIDGAC prd_det_notificacion(T_GENM_NOTIFICACION_SIIDGAC o_GENM_NOTIFICACION_SIIDGAC)
        {
            return new T_GENM_NOTIFICACION_SIIDGAC_DA().prd_det_notificacion(o_GENM_NOTIFICACION_SIIDGAC);
        }
    }
}
