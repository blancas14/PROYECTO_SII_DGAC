using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TIP_LICEN_TIP_HABIL_LN
    {
        public Dictionary<string, object> prd_inserta_gend_tip_lic_hab(T_GEND_TIP_LICEN_TIP_HABIL o_TMAE_TIP_LICEN_TIP_HABIL)
        {
            return new T_GEND_TIP_LICEN_TIP_HABIL_DA().prd_inserta_gend_tip_lic_hab(o_TMAE_TIP_LICEN_TIP_HABIL);
        }
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_tipo_habilitacion_Licencia(string Id_Tipo_Licencia)
        {
            return new T_GEND_TIP_LICEN_TIP_HABIL_DA().prd_sel_tipo_habilitacion_Licencia(Id_Tipo_Licencia);
        }
    }
}
