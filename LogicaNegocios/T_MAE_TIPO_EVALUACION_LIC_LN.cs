using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_EVALUACION_LIC_LN
    {
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_pag_tipo_evaluaion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_sel_pag_tipo_evaluaion(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC)
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_inserta_tipo_evaluacion(o_TMAE_TIPO_EVALUACION_LIC);
        }
        public T_MAE_TIPO_EVALUACION_LIC prd_det_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC)
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_det_tipo_evaluacion(o_TMAE_TIPO_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_actual_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC)
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_actual_tipo_evaluacion(o_TMAE_TIPO_EVALUACION_LIC);
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_habilitacion()
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_sel_tipo_evaluacion_habilitacion();
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_Licencia()
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_sel_tipo_evaluacion_Licencia();
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_Habilitacion()
        {
            return new T_MAE_TIPO_EVALUACION_LIC_DA().prd_sel_tipo_evaluacion_Habilitacion();
        }
    }
}
