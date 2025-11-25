using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADODPLANVIGILANCIA_DS_LN
    {
        public List<T_MAE_ESTADODPLANVIGILANCIA_DS> prd_sel_pag_estdplan_vigil_ds(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESTADODPLANVIGILANCIA_DS_DA().prd_sel_pag_estdplan_vigil_ds(descripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_ESTADODPLANVIGILANCIA_DS> prd_sel_estdplan_vigil_ds()
        {
            return new T_MAE_ESTADODPLANVIGILANCIA_DS_DA().prd_sel_estdplan_vigil_ds();
        }
        public T_MAE_ESTADODPLANVIGILANCIA_DS prd_det_estdplan_vigil_ds(T_MAE_ESTADODPLANVIGILANCIA_DS o_TMAE_ESTADODPLANVIGILANCIA_DS)
        {
            return new T_MAE_ESTADODPLANVIGILANCIA_DS_DA().prd_det_estdplan_vigil_ds(o_TMAE_ESTADODPLANVIGILANCIA_DS);
        }
        public Dictionary<string, object> prd_inserta_estdplan_vigil_ds(T_MAE_ESTADODPLANVIGILANCIA_DS o_TMAE_ESTADODPLANVIGILANCIA_DS)
        {
            return new T_MAE_ESTADODPLANVIGILANCIA_DS_DA().prd_inserta_estdplan_vigil_ds(o_TMAE_ESTADODPLANVIGILANCIA_DS);
        }
        public Dictionary<string, object> prd_actual_estdplan_vigil_ds(T_MAE_ESTADODPLANVIGILANCIA_DS o_TMAE_ESTADODPLANVIGILANCIA_DS)
        {
            return new T_MAE_ESTADODPLANVIGILANCIA_DS_DA().prd_actual_estdplan_vigil_ds(o_TMAE_ESTADODPLANVIGILANCIA_DS);
        }
    }
}
