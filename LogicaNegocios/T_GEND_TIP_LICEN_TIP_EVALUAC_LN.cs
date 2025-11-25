using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TIP_LICEN_TIP_EVALUAC_LN
    {
        public Dictionary<string, object> prd_inserta_gend_tip_habil_evaluacion(T_GEND_TIP_LICEN_TIP_EVALUAC o_TMAE_TIP_LICEN_TIP_EVALUAC)
        {
            return new T_GEND_TIP_LICEN_TIP_EVALUAC_DA().prd_inserta_gend_tip_habil_evaluacion(o_TMAE_TIP_LICEN_TIP_EVALUAC);
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_Evaluacion_Licencia(string Id_Tipo_Licencia)
        {
            return new T_GEND_TIP_LICEN_TIP_EVALUAC_DA().prd_sel_tipo_Evaluacion_Licencia(Id_Tipo_Licencia);
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_Evaluacion_Licencia_Venc_Apto_Lic()
        {
            return new T_GEND_TIP_LICEN_TIP_EVALUAC_DA().prd_sel_tipo_Evaluacion_Licencia_Venc_Apto_Lic();
        }
        
    }
}
