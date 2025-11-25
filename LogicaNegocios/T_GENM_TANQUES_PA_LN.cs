using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TANQUES_PA_LN
    {
        public Dictionary<string, object> prd_inserta_tanques_pa(T_GENM_TANQUES_PA o_TGENM_TANQUESPA)
        {
            return new T_GENM_TANQUES_PA_DA().prd_inserta_tanques_pa(o_TGENM_TANQUESPA);
        }
        public Dictionary<string, object> prd_actualiza_tanques_pa(T_GENM_TANQUES_PA o_TGENM_TANQUESPA)
        {
            return new T_GENM_TANQUES_PA_DA().prd_actualiza_tanques_pa(o_TGENM_TANQUESPA);
        }
    }
}
