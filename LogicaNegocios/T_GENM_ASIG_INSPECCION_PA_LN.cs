using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ASIG_INSPECCION_PA_LN
    {
        public Dictionary<string, object> prd_inserta_asig_inspeccion(T_GENM_ASIG_INSPECCION_PA o_TGENM_ASIGINSPECCIONPA)
        {
            return new T_GENM_ASIG_INSPECCION_PA_DA().prd_inserta_asig_inspeccion(o_TGENM_ASIGINSPECCIONPA);
        }
        public Dictionary<string, object> prd_inserta_asigna_inspeccion(T_GENM_ASIG_INSPECCION_PA o_TGENM_ASIGINSPECCIONPA)
        {
            return new T_GENM_ASIG_INSPECCION_PA_DA().prd_inserta_asigna_inspeccion(o_TGENM_ASIGINSPECCIONPA);
        }
        public Dictionary<string, object> prd_reasignar_inspeccion(T_GENM_ASIG_INSPECCION_PA o_TGENM_ASIGINSPECCIONPA)
        {
            return new T_GENM_ASIG_INSPECCION_PA_DA().prd_reasignar_inspeccion(o_TGENM_ASIGINSPECCIONPA);
        }

    }
}
