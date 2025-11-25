using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_LOCAL_MEDICO_LN
    {
        public List<T_MAE_LOCAL_MEDICO> prd_sel_pag_local_medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_LOCAL_MEDICO_DA().prd_sel_pag_local_medico(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_LOCAL_MEDICO prd_det_local_medico(T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO)
        {
            return new T_MAE_LOCAL_MEDICO_DA().prd_det_local_medico(o_MAE_LOCAL_MEDICO);
        }
        public Dictionary<string, object> prd_inserta_local_medico(T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO)
        {
            return new T_MAE_LOCAL_MEDICO_DA().prd_inserta_local_medico(o_MAE_LOCAL_MEDICO);
        }
        public Dictionary<string, object> prd_actualiza_local_medico(T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO)
        {
            return new T_MAE_LOCAL_MEDICO_DA().prd_actualiza_local_medico(o_MAE_LOCAL_MEDICO);
        }
    }
}
