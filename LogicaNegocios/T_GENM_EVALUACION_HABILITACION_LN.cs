using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVALUACION_HABILITACION_LN
    {
        public Dictionary<string, object> prd_inserta_evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_HAB)
        {
            return new T_GENM_EVALUACION_HABILITACION_DA().prd_inserta_evaluacion_Hab(o_TGENM_EVALUACION_HAB);
        }
        public List<T_GENM_EVALUACION_HABILITACION> prd_sel_pag_Evaluacion_Hab(string Id_Habilitacion)
        {
            return new T_GENM_EVALUACION_HABILITACION_DA().prd_sel_pag_Evaluacion_Hab(Id_Habilitacion);
        }
        public T_GENM_EVALUACION_HABILITACION prd_det_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_T_GENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_HABILITACION_DA().prd_det_Evaluacion_Hab(o_T_GENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_act_Evaluacion_Hab(T_GENM_EVALUACION_HABILITACION o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_HABILITACION_DA().prd_act_Evaluacion_Hab(o_TGENM_EVALUACION_LIC);
        }
    }
}
