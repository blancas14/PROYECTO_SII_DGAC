using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_CENTRO_MEDICO_LN
    {
        public List<T_MAE_TIPO_CENTRO_MEDICO> prd_sel_pag_centro_medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_CENTRO_MEDICO_DA().prd_sel_pag_centro_medico(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_CENTRO_MEDICO prd_det_centro_medico(T_MAE_TIPO_CENTRO_MEDICO o_MAE_CENTRO_MEDICO)
        {
            return new T_MAE_TIPO_CENTRO_MEDICO_DA().prd_det_centro_medico(o_MAE_CENTRO_MEDICO);
        }
        public Dictionary<string, object> prd_inserta_centro_medico(T_MAE_TIPO_CENTRO_MEDICO o_MAE_CENTRO_MEDICO)
        {
            return new T_MAE_TIPO_CENTRO_MEDICO_DA().prd_inserta_centro_medico(o_MAE_CENTRO_MEDICO);
        }
        public Dictionary<string, object> prd_actualiza_centro_medico(T_MAE_TIPO_CENTRO_MEDICO o_MAE_CENTRO_MEDICO)
        {
            return new T_MAE_TIPO_CENTRO_MEDICO_DA().prd_actualiza_centro_medico(o_MAE_CENTRO_MEDICO);
        }
        public List<T_MAE_TIPO_CENTRO_MEDICO> prd_select_centro_medico()
        {
            return new T_MAE_TIPO_CENTRO_MEDICO_DA().prd_select_centro_medico();
        }
    }
}
