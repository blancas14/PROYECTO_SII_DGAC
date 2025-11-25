using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_ESTADO_DISCREPANCIA_DS_LN
    {
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrepancia()
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_sel_estado_discrepancia();
        }
        public T_MAE_ESTADO_DISCREPANCIA_DS prd_select_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_select_est_discre_ds(o_T_MAE_ESTADO_DISCREPANCIA_DS);
        }
        public Dictionary<string, object> prd_inserta_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_inserta_est_discre_ds(o_T_MAE_ESTADO_DISCREPANCIA_DS);
        }
        public Dictionary<string, object> prd_actua_est_discre_ds(T_MAE_ESTADO_DISCREPANCIA_DS o_T_MAE_ESTADO_DISCREPANCIA_DS)
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_actua_est_discre_ds(o_T_MAE_ESTADO_DISCREPANCIA_DS);
        }
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_pag_est_discre_ds(string txtDescripcion, int NumPag, int CantRegxPag)
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_sel_pag_est_discre_ds(txtDescripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrep_ds()
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_sel_estado_discrep_ds();
        }
        public List<T_MAE_ESTADO_DISCREPANCIA_DS> prd_sel_estado_discrep_ds2()
        {
            return new T_MAE_ESTADO_DISCREPANCIA_DS_DA().prd_sel_estado_discrep_ds2();
        }
    }
}
