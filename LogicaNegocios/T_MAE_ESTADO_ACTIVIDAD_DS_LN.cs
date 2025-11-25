using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_ACTIVIDAD_DS_LN
    {
        public List<T_MAE_ESTADO_ACTIVIDAD_DS> prd_sel_pag_est_actividad_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADO_ACTIVIDAD_DS_DA().prd_sel_pag_est_actividad_ds(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_ESTADO_ACTIVIDAD_DS> prd_select_est_actividad_ds()
        {
            return new T_MAE_ESTADO_ACTIVIDAD_DS_DA().prd_select_est_actividad_ds();
        }
        public T_MAE_ESTADO_ACTIVIDAD_DS prd_det_est_actividad_ds(T_MAE_ESTADO_ACTIVIDAD_DS o_TMAE_ESTADO_ACTIVIDAD_DS)
        {
            return new T_MAE_ESTADO_ACTIVIDAD_DS_DA().prd_det_est_actividad_ds(o_TMAE_ESTADO_ACTIVIDAD_DS);
        }
        public Dictionary<string, object> prd_inserta_est_actividad_ds(T_MAE_ESTADO_ACTIVIDAD_DS o_TMAE_ESTADO_ACTIVIDAD_DS)
        {
            return new T_MAE_ESTADO_ACTIVIDAD_DS_DA().prd_inserta_est_actividad_ds(o_TMAE_ESTADO_ACTIVIDAD_DS);
        }
        public Dictionary<string, object> prd_actual_est_actividad_ds(T_MAE_ESTADO_ACTIVIDAD_DS o_TMAE_ESTADO_ACTIVIDAD_DS)
        {
            return new T_MAE_ESTADO_ACTIVIDAD_DS_DA().prd_actual_est_actividad_ds(o_TMAE_ESTADO_ACTIVIDAD_DS);
        }
    }
}
