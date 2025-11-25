using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INSPECTOR_DS_LN
    {
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_select_tipo_inspector_ds()
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_select_tipo_inspector_ds();
        }
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_sel_pag_tip_inspec_ds(string descripcion, string txtCoordinacion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_sel_pag_tip_inspec_ds(descripcion, txtCoordinacion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_INSPECTOR_DS prd_det_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_det_tip_inspec_ds(o_TMAE_TIPO_INSPECTOR_DS);
        }
        public Dictionary<string, object> prd_inserta_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_inserta_tip_inspec_ds(o_TMAE_TIPO_INSPECTOR_DS);
        }
        public Dictionary<string, object> prd_actualiza_tip_inspec_ds(T_MAE_TIPO_INSPECTOR_DS o_TMAE_TIPO_INSPECTOR_DS)
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_actualiza_tip_inspec_ds(o_TMAE_TIPO_INSPECTOR_DS);
        }
        public List<T_MAE_TIPO_INSPECTOR_DS> prd_sel_tip_inspec_cordtec_ds(int In_Id_Coordinacion_Tecnica)
        {
            return new T_MAE_TIPO_INSPECTOR_DS_DA().prd_sel_tip_inspec_cordtec_ds(In_Id_Coordinacion_Tecnica);
        }
    }
}
