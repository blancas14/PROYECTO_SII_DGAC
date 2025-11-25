using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_RESULTADO_EXAMEN_LN
    {
        public List<T_MAE_TIPO_RESULTADO_EXAMEN> prd_sel_pag_tip_result_exa(string txtDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_RESULTADO_EXAMEN_DA().prd_sel_pag_tip_result_exa(txtDescripcion, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_RESULTADO_EXAMEN> prd_select_tip_result_exa()
        {
            return new T_MAE_TIPO_RESULTADO_EXAMEN_DA().prd_select_tip_result_exa();
        }
        public T_MAE_TIPO_RESULTADO_EXAMEN prd_det_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            return new T_MAE_TIPO_RESULTADO_EXAMEN_DA().prd_det_tip_result_exa(o_T_MAE_TIPO_RESULTADO_EXAMEN);
        }
        public Dictionary<string, object> prd_inserta_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            return new T_MAE_TIPO_RESULTADO_EXAMEN_DA().prd_inserta_tip_result_exa(o_T_MAE_TIPO_RESULTADO_EXAMEN);
        }
        public Dictionary<string, object> prd_actualiza_tip_result_exa(T_MAE_TIPO_RESULTADO_EXAMEN o_T_MAE_TIPO_RESULTADO_EXAMEN)
        {
            return new T_MAE_TIPO_RESULTADO_EXAMEN_DA().prd_actualiza_tip_result_exa(o_T_MAE_TIPO_RESULTADO_EXAMEN);
        }

    }
}
