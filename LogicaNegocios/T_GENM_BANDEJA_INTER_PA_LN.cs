using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_BANDEJA_INTER_PA_LN
    {
        public Dictionary<string, object> prd_inserta_paso_uno_bandeja(T_GENM_BANDEJA_INTER_PA o_T_Genm_Bandeja_Inter_PA)
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_inserta_paso_uno_bandeja(o_T_Genm_Bandeja_Inter_PA);
        }
        public List<T_GENM_BANDEJA_INTER_PA> prd_sel_emp_inter_bandeja(string XPERSONA_JURIDICA, string txtMatricula, string In_TipoAeronave, string XESTADO, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_sel_emp_inter_bandeja(XPERSONA_JURIDICA, txtMatricula, In_TipoAeronave, XESTADO, NumPag, CantRegxPag);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_juridica()
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_sel_per_juridica();
        }
        public Dictionary<string, object> prd_actualiza_bandeja_inter_pa(T_GENM_BANDEJA_INTER_PA o_T_Genm_Bandeja_Inter_PA)
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_actualiza_bandeja_inter_pa(o_T_Genm_Bandeja_Inter_PA);
        }
        public T_GENM_BANDEJA_INTER_PA prd_sel_bande_inter_aero_pa(string XIDAERONAVEPA)
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_sel_bande_inter_aero_pa(XIDAERONAVEPA);
        }
        public Dictionary<string, object> prd_act_sol_aer_int_pa(T_GENM_AERONAVE_PA o_T_Genm_Bandeja_Inter_PA)
        {
            return new T_GENM_BANDEJA_INTER_PA_DA().prd_act_sol_aer_int_pa(o_T_Genm_Bandeja_Inter_PA);
        }
    }
}