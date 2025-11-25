using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HELICES_PA_LN
    {
        public Dictionary<string, object> prd_inserta_helices_pa(T_GENM_HELICES_PA o_TGENM_HELICESPA)
        {
            return new T_GENM_HELICES_PA_DA().prd_inserta_helices_pa(o_TGENM_HELICESPA);
        }
        public Dictionary<string, object> prd_actualiza_helices_pa(T_GENM_HELICES_PA o_TGENM_HELICESPA)
        {
            return new T_GENM_HELICES_PA_DA().prd_actualiza_helices_pa(o_TGENM_HELICESPA);
        }
        public List<T_GENM_HELICES_PA> prd_select_helices_pa(string XAERONAVE_PA)
        {
            return new T_GENM_HELICES_PA_DA().prd_select_helices_pa(XAERONAVE_PA);
        }
        public List<T_GENM_HELICES_PA> prd_detalle_helice_aeronave_pa(string XHELICES)
        {
            return new T_GENM_HELICES_PA_DA().prd_detalle_helice_aeronave_pa(XHELICES);
        }
        public List<T_GENM_HELICES_PA> prd_select_pag_helices_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_HELICES_PA_DA().prd_select_pag_helices_pa(XAERONAVE_PA, NumPag, CantRegxPag);
        }
        public List<T_GENM_HELICES_PA> prd_sel_pag_helices_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_HELICES_PA_DA().prd_sel_pag_helices_pa(XAERONAVE_PA, NumPag, CantRegxPag);
        }
    }
}
