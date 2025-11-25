using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HELICOPTERO_PA_LN
    {
        public List<T_GENM_HELICOPTERO_PA> prd_select_helicoptero_pa(string XAERONAVE_PA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_select_helicoptero_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_helicoptero_pa(T_GENM_HELICOPTERO_PA o_TGENM_HELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_inserta_helicoptero_pa(o_TGENM_HELICOPTEROPA);
        }
        public Dictionary<string, object> prd_actualiza_helicoptero_pa(T_GENM_HELICOPTERO_PA o_TGENM_HELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_actualiza_helicoptero_pa(o_TGENM_HELICOPTEROPA);
        }
        public List<T_GEND_HELICE_HELICOP_PA> prd_select_helice_helicop_pa(string XHELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_select_helice_helicop_pa(XHELICOPTEROPA);
        }
        public List<T_MAE_POS_HELICE_HELICOP_PA> prd_select_pos_helice_helic_pa()
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_select_pos_helice_helic_pa();
        }
        public Dictionary<string, object> prd_insert_helice_helicop_pa(T_GEND_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
             return new T_GENM_HELICOPTERO_PA_DA().prd_insert_helice_helicop_pa(o_TGENM_HELICOPTEROPA);
        }
        public Dictionary<string, object> prd_act_helice_helicop_pa(T_GEND_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_act_helice_helicop_pa(o_TGENM_HELICOPTEROPA);
        }
        public Dictionary<string, object> prd_inserta_pala_helice_pa(T_GEND_PALA_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_inserta_pala_helice_pa(o_TGENM_HELICOPTEROPA);
        }
        public Dictionary<string, object> prd_actualiza_pala_helice_pa(T_GEND_PALA_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_actualiza_pala_helice_pa(o_TGENM_HELICOPTEROPA);
        }
        public List<T_GEND_PALA_HELICE_HELICOP_PA> prd_select_pala_helice_pa(string XPALA_HELICE_HELICOP_PA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_select_pala_helice_pa(XPALA_HELICE_HELICOP_PA);
        }
        public T_GEND_HELICE_HELICOP_PA prd_sel_helice_helicop_pa(string XHELICOPTEROPA)
        {
            return new T_GENM_HELICOPTERO_PA_DA().prd_sel_helice_helicop_pa(XHELICOPTEROPA);
        }
    }
}
