using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_TEC_AERONAVE_PA_LN
    {
        public Dictionary<string, object> prd_inserta_dat_tec_aer_pa(T_GENM_DATOS_TEC_AERONAVE_PA o_TGENM_DATOSTECAERONAVEPA)
        {
            return new T_GENM_DATOS_TEC_AERONAVE_PA_DA().prd_inserta_dat_tec_aer_pa(o_TGENM_DATOSTECAERONAVEPA);
        }
        public Dictionary<string, object> prd_actualiza_dat_tec_aer_pa(T_GENM_DATOS_TEC_AERONAVE_PA o_TGENM_DATOSTECAERONAVEPA)
        {
            return new T_GENM_DATOS_TEC_AERONAVE_PA_DA().prd_actualiza_dat_tec_aer_pa(o_TGENM_DATOSTECAERONAVEPA);
        }
    }
}
