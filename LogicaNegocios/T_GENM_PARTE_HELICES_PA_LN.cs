using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PARTE_HELICES_PA_LN
    {
        public List<T_GENM_PARTE_HELICES_PA> prd_sel_pag_parte_helice_pa(string CONTREGISTRO, string ITEM, string txtSituacionHelice, string txtMesParteAeronave, string txtAnioParteAeronave, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PARTE_HELICES_PA_DA().prd_sel_pag_parte_helice_pa(CONTREGISTRO, ITEM, txtSituacionHelice, txtMesParteAeronave, txtAnioParteAeronave, NumPag, CantRegxPag);
        }
        public T_GENM_PARTE_HELICES_PA prd_detalle_parte_helice_pa(T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA)
        {
            return new T_GENM_PARTE_HELICES_PA_DA().prd_detalle_parte_helice_pa(o_TGENM_PARTEHELICEPA);
        }
        public Dictionary<string, object> prd_inserta_parte_helices_pa(T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA)
        {
            return new T_GENM_PARTE_HELICES_PA_DA().prd_inserta_parte_helices_pa(o_TGENM_PARTEHELICEPA);
        }

        public Dictionary<string, object> Prd_Delete_ParteMensual(T_GENM_PARTE_HELICES_PA o_T_GENM_PARTE_HELICES_PA)
        {
            return new T_GENM_PARTE_HELICES_PA_DA().Prd_Delete_ParteMensual(o_T_GENM_PARTE_HELICES_PA);
        }
        public Dictionary<string, object> prd_update_parte_helices_pa(T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA)
        {
            return new T_GENM_PARTE_HELICES_PA_DA().prd_update_parte_helices_pa(o_TGENM_PARTEHELICEPA);
        }

    }
}
