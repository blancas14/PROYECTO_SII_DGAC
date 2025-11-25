using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MONITOREO_EXAM_COMLING_LN
    {
        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Search_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve)
        {
            return new T_GEND_MONITOREO_EXAM_COMLING_DA().prd_Search_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve);
        }

        public Dictionary<string, object> prd_Cancel_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            return new T_GEND_MONITOREO_EXAM_COMLING_DA().prd_Cancel_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);
        }

        public Dictionary<string, object> prd_Switch_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Eval_Comling)
        {
            throw new NotImplementedException();
        }

        public Dictionary<string, object> prd_Enable_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            return new T_GEND_MONITOREO_EXAM_COMLING_DA().prd_Enable_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);
        }

        public Dictionary<string, object> prd_Finish_Evaluacion_Comling_Pve(T_GEND_MONITOREO_EXAM_COMLING o_Gend_Monitoreo_Exam_Comling)
        {
            return new T_GEND_MONITOREO_EXAM_COMLING_DA().prd_Finish_Evaluacion_Comling_Pve(o_Gend_Monitoreo_Exam_Comling);
        }

        //public T_GENM_EVALUACION_COMLING_PVE prd_Buscar_Evaluacion_Comling_Pve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Evaluacion_Comling_Pve)
        //{
        //    return new T_GEND_MONITOREO_EXAM_COMLING_DA().prd_Buscar_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve);
        //}
    }
}
