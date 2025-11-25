using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_OPERACIONALES_PA_LN
    {
        public Dictionary<string, object> prd_inserta_dat_operac_pa(T_GENM_DATOS_OPERACIONALES_PA o_TGENM_DATOSOPERACIONALESPA)
        {
            return new T_GENM_DATOS_OPERACIONALES_PA_DA().prd_inserta_dat_operac_pa(o_TGENM_DATOSOPERACIONALESPA);
        }
        public Dictionary<string, object> prd_actualiza_dat_operac_pa(T_GENM_DATOS_OPERACIONALES_PA o_TGENM_DATOSOPERACIONALESPA)
        {
            return new T_GENM_DATOS_OPERACIONALES_PA_DA().prd_actualiza_dat_operac_pa(o_TGENM_DATOSOPERACIONALESPA);
        }
    }
}
