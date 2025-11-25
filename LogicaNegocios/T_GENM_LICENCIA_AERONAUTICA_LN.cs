using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_LICENCIA_AERONAUTICA_LN
    {
        public Dictionary<string, object> prd_Login_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Login_Usuario_Pa(o_Genm_Usuario_Pa);
        }

        public T_GENM_USUARIO_PA prd_Get_Usuario_Pa(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Get_Usuario_Pa(XID_USUARIO_PA);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_Get_Personal_Aeronautico(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Get_Personal_Aeronautico(XID_USUARIO_PA);
        }

        public List<T_GENM_LICENCIA> prd_Select_Licencia(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Licencia(XID_USUARIO_PA);
        }

        public T_GENM_LICENCIA prd_Get_Licencia(string XID_LICENCIA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Get_Licencia(XID_LICENCIA);
        }

        public Dictionary<string, object> prd_Validate_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Validate_Usuario_Pa(o_Genm_Usuario_Pa);
        }

        public List<T_MAE_TIPO_LICENCIA> prd_Select_Tipo_Licencia()
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Tipo_Licencia();
        }

        public Dictionary<string, object> prd_Insert_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Insert_Usuario_Pa(o_Genm_Usuario_Pa);
        }

        public List<T_GENM_EVALUACION_LIC> prd_Select_Nivel_Oaci(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Nivel_Oaci(XID_USUARIO_PA);
        }

        public T_GENM_RECORD_HORA prd_Select_Record_Hora(string XID_USUARIO_PA, string XID_TIPO_FUNCION)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Record_Hora(XID_USUARIO_PA, XID_TIPO_FUNCION);
        }

        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Select_Reserva_Examen_Pve(string XID_USUARIO_PA, string XSTART_DATE, string XEND_DATE)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Reserva_Examen_Pve(XID_USUARIO_PA, XSTART_DATE, XEND_DATE);
        }

        public T_GENM_RES_EVAL_EXAMEN prd_Get_Res_Eval_Examen(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Get_Res_Eval_Examen(XID_USUARIO_PA);
        }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_Select_Vinculo_Laboral(string XID_USUARIO_PA)
        {
            return new T_GENM_LICENCIA_AERONAUTICA_DA().prd_Select_Vinculo_Laboral(XID_USUARIO_PA);
        }
    }
}
