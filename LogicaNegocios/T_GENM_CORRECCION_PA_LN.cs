using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CORRECCION_PA_LN
    {
        public Dictionary<string, object> prd_inserta_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_inserta_correccion_pa(o_TGENM_CORRECCIONPA);
        }
        public Dictionary<string, object> prd_actualiza_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_actualiza_correccion_pa(o_TGENM_CORRECCIONPA);
        }
        public Dictionary<string, object> prd_crud_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_crud_correccion_pa(o_TGENM_CORRECCIONPA);
        }
        public Dictionary<string, object> prd_delete_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_delete_correccion_pa(o_TGENM_CORRECCIONPA);
        }
        public Dictionary<string, object> prd_corregido_correccion_pa(T_GENM_CORRECCION_PA o_TGENM_CORRECCIONPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_corregido_correccion_pa(o_TGENM_CORRECCIONPA);
        }
        public List<T_GENM_CORRECCION_PA> prd_sel_correccion_pa(string XAERONAVEPA)
        {
            return new T_GENM_CORRECCION_PA_DA().prd_sel_correccion_pa(XAERONAVEPA);
        }
    }
}
