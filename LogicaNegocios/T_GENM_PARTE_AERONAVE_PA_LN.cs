using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PARTE_AERONAVE_PA_LN
    {
        public Dictionary<string, object> prd_inserta_parte_aero_pa(T_GENM_PARTE_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_inserta_parte_aero_pa(o_TGEND_AERONAVEPABANDEJA);
        }
        public List<T_GENM_PARTE_AERONAVE_PA> prd_sel_pag_parte_aeronave(string CONTREGISTRO, string XTIPO_SITU, string txtMesParteAeronave, string txtAnioParteAeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_sel_pag_parte_aeronave(CONTREGISTRO, XTIPO_SITU, txtMesParteAeronave, txtAnioParteAeronave, NumPag, CantRegxPag);
        }
        public T_GENM_PARTE_AERONAVE_PA prd_detalle_parte_aeronave_pa(T_GENM_PARTE_AERONAVE_PA o_TGENM_PARTEAERONAVEPA)
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_detalle_parte_aeronave_pa(o_TGENM_PARTEAERONAVEPA);
        }
        public List<T_GENM_PARTE_AERONAVE_PA> prd_select_ano()
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_select_ano();
        }
        public List<T_GENM_PARTE_AERONAVE_PA> prd_select_mes()
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_select_mes();
        }

        public Dictionary<string, object> prd_actualiza_parte_aero_pa(T_GENM_PARTE_AERONAVE_PA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().prd_actualiza_parte_aero_pa(o_TGEND_AERONAVEPABANDEJA);
        }

        public Dictionary<string, object> Prd_Delete_ParteMensual(T_GENM_PARTE_AERONAVE_PA o_T_GENM_PARTE_AERONAVE_PA)
        {
            return new T_GENM_PARTE_AERONAVE_PA_DA().Prd_Delete_ParteMensual(o_T_GENM_PARTE_AERONAVE_PA);
        }

    }
}
