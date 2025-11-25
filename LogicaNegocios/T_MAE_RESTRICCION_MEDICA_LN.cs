using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_RESTRICCION_MEDICA_LN
    {
        public List<T_MAE_RESTRICCION_MEDICA> prd_sel_pag_restric_medica(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_RESTRICCION_MEDICA_DA().prd_sel_pag_restric_medica(txtDescripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_RESTRICCION_MEDICA> prd_select_restric_medica()
        {
            return new T_MAE_RESTRICCION_MEDICA_DA().prd_select_restric_medica();
        }
        public T_MAE_RESTRICCION_MEDICA prd_det_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            return new T_MAE_RESTRICCION_MEDICA_DA().prd_det_restric_medica(o_T_MAE_RESTRICCION_MEDICA);
        }
        public Dictionary<string, object> prd_inserta_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            return new T_MAE_RESTRICCION_MEDICA_DA().prd_inserta_restric_medica(o_T_MAE_RESTRICCION_MEDICA);
        }
        public Dictionary<string, object> prd_actualiza_restric_medica(T_MAE_RESTRICCION_MEDICA o_T_MAE_RESTRICCION_MEDICA)
        {
            return new T_MAE_RESTRICCION_MEDICA_DA().prd_actualiza_restric_medica(o_T_MAE_RESTRICCION_MEDICA);
        }

    }
}
