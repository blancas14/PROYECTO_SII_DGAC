using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRENES_PA_LN
    {
        public List<T_GENM_TRENES_PA> prd_select_trenes_pa(string XAERONAVE_PA)
        {
            return new T_GENM_TRENES_PA_DA().prd_select_trenes_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_trenes_pa(T_GENM_TRENES_PA o_TGENM_TRENESPA)
        {
            return new T_GENM_TRENES_PA_DA().prd_inserta_trenes_pa(o_TGENM_TRENESPA);
        }

        public Dictionary<string, object> prd_actualiza_trenes_pa(T_GENM_TRENES_PA o_TGENM_TRENESPA)
        {
            return new T_GENM_TRENES_PA_DA().prd_actualiza_trenes_pa(o_TGENM_TRENESPA);
        }
    }
}
