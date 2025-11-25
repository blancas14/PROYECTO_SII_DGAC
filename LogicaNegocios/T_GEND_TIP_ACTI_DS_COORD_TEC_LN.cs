using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TIP_ACTI_DS_COORD_TEC_LN
    {
        public List<T_GEND_TIP_ACTI_DS_COORD_TEC> prd_sel_pag_tip_act_ds_cor_tec( string txtCoordinacionTecnica, string txtTipoActividadDS, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_TIP_ACTI_DS_COORD_TEC_DA().prd_sel_pag_tip_act_ds_cor_tec( txtCoordinacionTecnica, txtTipoActividadDS, NumPag, CantRegxPag);
        }
        public T_GEND_TIP_ACTI_DS_COORD_TEC prd_det_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            return new T_GEND_TIP_ACTI_DS_COORD_TEC_DA().prd_det_tip_act_ds_cor_tec(o_TGEND_TIP_ACTI_DS_COORD_TEC);
        }
        public Dictionary<string, object> prd_inserta_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            return new T_GEND_TIP_ACTI_DS_COORD_TEC_DA().prd_inserta_tip_act_ds_cor_tec(o_TGEND_TIP_ACTI_DS_COORD_TEC);
        }
        public Dictionary<string, object> prd_act_tip_act_ds_cor_tec(T_GEND_TIP_ACTI_DS_COORD_TEC o_TGEND_TIP_ACTI_DS_COORD_TEC)
        {
            return new T_GEND_TIP_ACTI_DS_COORD_TEC_DA().prd_act_tip_act_ds_cor_tec(o_TGEND_TIP_ACTI_DS_COORD_TEC);
        }

    }
}
