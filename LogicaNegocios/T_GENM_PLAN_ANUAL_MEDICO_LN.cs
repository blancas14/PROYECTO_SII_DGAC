using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PLAN_ANUAL_MEDICO_LN
    {
        public T_GENM_PLAN_ANUAL_MEDICO prd_get_data_plan_anual(T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_get_data_plan_anual(o_Plan_Anual);
        }

        public StringBuilder prd_get_plan_anual_medico(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_get_plan_anual_medico(o_T_Genm_Plan_Anual_PS);
        }
        public Dictionary<string, object> prd_reg_plan_anual_cont_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS, int Cantidad)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Anual_PS, Cantidad);
        }
        public Dictionary<string, object> prd_reg_plan_anual_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_reg_plan_anual_ds(o_T_Genm_Plan_Anual_PS);
        }
        public List<T_GENM_PLAN_ANUAL_MEDICO> prd_lista_plan_anual_mes_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Medico, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_lista_plan_anual_mes_ds(o_T_Genm_Plan_Medico, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_act_estado_plan_anual(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_act_estado_plan_anual(o_T_Genm_Plan_Anual_PS);
        }
        public Dictionary<string, object> prd_aprueba_plan_masivo(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_aprueba_plan_masivo(o_T_Genm_Plan_Anual_PS);
        }
        public List<T_GENM_USUARIO> prd_send_correo(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico)
        {
            return new T_GENM_PLAN_ANUAL_MEDICO_DA().prd_send_correo(o_T_Genm_Plan_Anual_Medico);
        }
    }
}