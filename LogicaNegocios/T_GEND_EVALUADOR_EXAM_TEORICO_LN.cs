using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;

namespace LogicaNegocios
{
    public class T_GEND_EVALUADOR_EXAM_TEORICO_LN
    {
        public Dictionary<string, object> prd_Join_Evaluador_Exam_Teorico(T_GEND_EVALUADOR_EXAM_TEORICO o_Gend_Evaluador_Exam_Teorico)
        {
            return new T_GEND_EVALUADOR_EXAM_TEORICO_DA().prd_Join_Evaluador_Exam_Teorico(o_Gend_Evaluador_Exam_Teorico);
        }

        public Dictionary<string, object> prd_Leave_Evaluador_Exam_Teorico(T_GEND_EVALUADOR_EXAM_TEORICO o_Aux_Evaluador_Exam_Teorico)
        {
            return new T_GEND_EVALUADOR_EXAM_TEORICO_DA().prd_Leave_Evaluador_Exam_Teorico(o_Aux_Evaluador_Exam_Teorico);
        }

        public List<T_GEND_EVALUADOR_EXAM_TEORICO> prd_Select_Evaluador_Exam_Teorico()
        {
            return new T_GEND_EVALUADOR_EXAM_TEORICO_DA().prd_Select_Evaluador_Exam_Teorico();
        }
    }
}
