using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_LUGAR_DS_LN
    {
        public List<T_MAE_TIPO_LUGAR_DS> prd_sel_pag_tipo_lugar_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_sel_pag_tipo_lugar_ds(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_LUGAR_DS> prd_select_tipo_lugar_ds()
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_select_tipo_lugar_ds();
        }
        public List<T_MAE_TIPO_LUGAR_DS> prd_select_tip_lug_avse_ds()
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_select_tip_lug_avse_ds();
        }
        public T_MAE_TIPO_LUGAR_DS prd_det_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_det_tipo_lugar_ds(o_TMAE_TIPO_LUGAR_DS);
        }
        public Dictionary<string, object> prd_inserta_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_inserta_tipo_lugar_ds(o_TMAE_TIPO_LUGAR_DS);
        }
        public Dictionary<string, object> prd_actualiza_tipo_lugar_ds(T_MAE_TIPO_LUGAR_DS o_TMAE_TIPO_LUGAR_DS)
        {
            return new T_MAE_TIPO_LUGAR_DS_DA().prd_actualiza_tipo_lugar_ds(o_TMAE_TIPO_LUGAR_DS);
        }
    }
}
