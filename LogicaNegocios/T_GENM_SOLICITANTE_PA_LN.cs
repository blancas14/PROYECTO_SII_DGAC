using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SOLICITANTE_PA_LN
    {
        public Dictionary<string, object> prd_inserta_solicitante_pa(T_GENM_SOLICITANTE_PA o_TGENM_SOLICITANTEPA)
        {
            return new T_GENM_SOLICITANTE_PA_DA().prd_inserta_solicitante_pa(o_TGENM_SOLICITANTEPA);
        }
        public Dictionary<string, object> prd_actualiza_solicitante_pa(T_GENM_SOLICITANTE_PA o_TGENM_SOLICITANTEPA)
        {
            return new T_GENM_SOLICITANTE_PA_DA().prd_actualiza_solicitante_pa(o_TGENM_SOLICITANTEPA);
        }
    }
}
