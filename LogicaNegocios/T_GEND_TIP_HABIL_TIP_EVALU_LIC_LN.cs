using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TIP_HABIL_TIP_EVALU_LIC_LN
    {
        public Dictionary<string, object> prd_inserta_gend_tip_habil_evaluacion(T_GEND_TIP_HABIL_TIP_EVALU_LIC o_TMAE_TIP_HABIL_TIP_EVALU_LIC)
        {
            return new T_GEND_TIP_HABIL_TIP_EVALU_LIC_DA().prd_inserta_gend_tip_habil_evaluacion(o_TMAE_TIP_HABIL_TIP_EVALU_LIC);
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_select_tipo_Evaluacion_Hab(string Id_Tipo_Habilitacion)
        {
            return new T_GEND_TIP_HABIL_TIP_EVALU_LIC_DA().prd_select_tipo_Evaluacion_Hab(Id_Tipo_Habilitacion);
        }
    }
}
