using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MEDICO_EVALUADOR_LN
    {
        public List<T_MAE_MEDICO_EVALUADOR> prd_sel_pag_medico_evaluador(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_MEDICO_EVALUADOR_DA().prd_sel_pag_medico_evaluador(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_MEDICO_EVALUADOR prd_det_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_MAE_MEDICO_EVALUADOR)
        {
            return new T_MAE_MEDICO_EVALUADOR_DA().prd_det_medico_evaluador(o_MAE_MEDICO_EVALUADOR);
        }
        public Dictionary<string, object> prd_inserta_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_MAE_MEDICO_EVALUADOR)
        {
            return new T_MAE_MEDICO_EVALUADOR_DA().prd_inserta_medico_evaluador(o_MAE_MEDICO_EVALUADOR);
        }
        public Dictionary<string, object> prd_actualiza_medico_evaluador(T_MAE_MEDICO_EVALUADOR o_MAE_MEDICO_EVALUADOR)
        {
            return new T_MAE_MEDICO_EVALUADOR_DA().prd_actualiza_medico_evaluador(o_MAE_MEDICO_EVALUADOR);
        }
    }
}
