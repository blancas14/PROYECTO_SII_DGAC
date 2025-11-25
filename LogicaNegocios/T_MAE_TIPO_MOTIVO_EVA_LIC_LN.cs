using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_MOTIVO_EVA_LIC_LN
    {
        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> prd_sel_pag_tip_mot_eva_lic(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_MOTIVO_EVA_LIC_DA().prd_sel_pag_tip_mot_eva_lic(txtDescripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> prd_select_tip_mot_eva_lic()
        {
            return new T_MAE_TIPO_MOTIVO_EVA_LIC_DA().prd_select_tip_mot_eva_lic();
        }
        public T_MAE_TIPO_MOTIVO_EVA_LIC prd_det_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            return new T_MAE_TIPO_MOTIVO_EVA_LIC_DA().prd_det_tip_mot_eva_lic(o_T_MAE_TIPO_MOTIVO_EVA_LIC);
        }
        public Dictionary<string, object> prd_inserta_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            return new T_MAE_TIPO_MOTIVO_EVA_LIC_DA().prd_inserta_tip_mot_eva_lic(o_T_MAE_TIPO_MOTIVO_EVA_LIC);
        }
        public Dictionary<string, object> prd_actualiza_tip_mot_eva_lic(T_MAE_TIPO_MOTIVO_EVA_LIC o_T_MAE_TIPO_MOTIVO_EVA_LIC)
        {
            return new T_MAE_TIPO_MOTIVO_EVA_LIC_DA().prd_actualiza_tip_mot_eva_lic(o_T_MAE_TIPO_MOTIVO_EVA_LIC);
        }
    }
}
