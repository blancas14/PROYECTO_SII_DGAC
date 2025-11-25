using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_AREA_EVALUACION_LN
    {
        public List<T_MAE_AREA_EVALUACION> prd_sel_pag_AreaEvaluacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_AREA_EVALUACION_DA().prd_sel_pag_AreaEvaluacion(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_AREA_EVALUACION prd_det_AreaEvaluacion(T_MAE_AREA_EVALUACION o_MAE_AREA_EVALUACION)
        {
            return new T_MAE_AREA_EVALUACION_DA().prd_det_AreaEvaluacion(o_MAE_AREA_EVALUACION);
        }
        public Dictionary<string, object> prd_inserta_AreaEvaluacion(T_MAE_AREA_EVALUACION o_MAE_AREA_EVALUACION)
        {
            return new T_MAE_AREA_EVALUACION_DA().prd_inserta_AreaEvaluacion(o_MAE_AREA_EVALUACION);
        }
        public Dictionary<string, object> prd_actualiza_AreaEvaluacion(T_MAE_AREA_EVALUACION o_MAE_AREA_EVALUACION)
        {
            return new T_MAE_AREA_EVALUACION_DA().prd_actualiza_AreaEvaluacion(o_MAE_AREA_EVALUACION);
        }
        public List<T_MAE_AREA_EVALUACION> prd_select_AreaEvaluacion()
        {
            return new T_MAE_AREA_EVALUACION_DA().prd_select_AreaEvaluacion();
        }
    }
}
