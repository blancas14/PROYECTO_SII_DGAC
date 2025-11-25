using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EVALUACION_COMLING_PREG_LN
    {
        public T_GEND_EVALUACION_COMLING prd_Get_Evaluacion_Comling_Preg(string XID_EVALUACION_COMLING_PVE, int NRO_PREGUNTA)
        {
            return new T_GEND_EVALUACION_COMLING_PREG_DA().prd_Get_Evaluacion_Comling_Preg(XID_EVALUACION_COMLING_PVE, NRO_PREGUNTA);
        }
        public T_GEND_EVALUACION_COMLING prd_Get_Evaluacion_Comling_Preg_2(string XID_EVALUACION_COMLING_PVE, int NRO_PREGUNTA, int NRO_PARTE_PREG)
        {
            return new T_GEND_EVALUACION_COMLING_PREG_DA().prd_Get_Evaluacion_Comling_Preg_2(XID_EVALUACION_COMLING_PVE, NRO_PREGUNTA, NRO_PARTE_PREG);
        }
        public (int siguienteNroPregunta, int siguienteNroPartePreg) prd_Get_Next_Question_Moment(string XID_EVALUACION_COMLING_PVE)
        {
            return new T_GEND_EVALUACION_COMLING_PREG_DA().Get_Next_Question_AND_MOMENT(XID_EVALUACION_COMLING_PVE);
        }

        public Dictionary<string, object> prd_Update_Evaluacion_Comling_Preg(T_GEND_EVALUACION_COMLING o_Gend_Evaluacion_Comling_Preg)
        {
            return new T_GEND_EVALUACION_COMLING_PREG_DA().prd_Update_Evaluacion_Comling_Preg(o_Gend_Evaluacion_Comling_Preg);
        }
        public List<T_GEND_EVALUACION_COMLING> prd_Get_Evaluacion_Comling(string XID_EVALUACION_COMLING_PVE)
        {
            return new T_GEND_EVALUACION_COMLING_PREG_DA().prd_Get_Evaluacion_Comling(XID_EVALUACION_COMLING_PVE);
        }
    }
}
