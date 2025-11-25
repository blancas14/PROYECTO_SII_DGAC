using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIFICACION_AVSEC_DSA_LN
    {
        public Dictionary<string, object> prd_inserta_notifi_avsec_dsa(T_GENM_NOTIFICACION_AVSEC_DSA o_GENM_NOTIFICACION_AVSEC_DSA)
        {
            return new T_GENM_NOTIFICACION_AVSEC_DSA_DA().prd_inserta_notifi_avsec_dsa(o_GENM_NOTIFICACION_AVSEC_DSA);
        }
    }
}
