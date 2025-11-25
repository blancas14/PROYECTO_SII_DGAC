using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PLAN_ANUAL_PS_LN
    {
        public T_GENM_PLAN_ANUAL_PS prd_get_data_plan_anual(T_GENM_PLAN_ANUAL_PS o_Plan_Anual)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_get_data_plan_anual(o_Plan_Anual);
        }
        
        public StringBuilder prd_get_plan_anual_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS, string PersonaJuridica = "")
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_get_plan_anual_ps(o_T_Genm_Plan_Anual_PS, PersonaJuridica);
        }
        public Dictionary<string, object> prd_reg_plan_ps_cont(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS, int Cantidad)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_reg_plan_ps_cont(o_T_Genm_Plan_Anual_PS, Cantidad);
        }
        public Dictionary<string, object> prd_insert_plan_masivo_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_insert_plan_masivo_ps(o_T_Genm_Plan_Anual_PS);
        }
        public List<T_GENM_PLAN_ANUAL_PS> prd_lista_plan_mes_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_lista_plan_mes_ps(o_T_Genm_Plan_Anual_PS, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_reprogramacion_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_inserta_reprogramacion_ps(o_T_Genm_Plan_Anual_PS);
        }
        public Dictionary<string, object> prd_inserta_desaprobacion_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_PS_DA().prd_inserta_desaprobacion_ps(o_T_Genm_Plan_Anual_PS);
        }
        
    }
}
