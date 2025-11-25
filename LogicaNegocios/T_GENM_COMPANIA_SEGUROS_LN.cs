using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COMPANIA_SEGUROS_LN
    {
        public List<T_GENM_COMPANIA_SEGUROS> prd_select_compañia_seguros()
        {
            return new T_GENM_COMPANIA_SEGUROS_DA().prd_select_compañia_seguros();
        }

        public List<T_GENM_COMPANIA_SEGUROS> prd_sel_pag_CompaniaSeguro(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_COMPANIA_SEGUROS_DA().prd_sel_pag_CompaniaSeguro(descripcion,NumPag,CantRegxPag);
        }

        public T_GENM_COMPANIA_SEGUROS prd_det_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_GENM_COMPANIA_SEGUROS)
        {
            return new T_GENM_COMPANIA_SEGUROS_DA().prd_det_CompaniaSeguro(o_GENM_COMPANIA_SEGUROS);
        }

        public Dictionary<string, object> prd_inserta_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_TGENM_COMPANIA_SEGUROS)
        {
            return new T_GENM_COMPANIA_SEGUROS_DA().prd_inserta_CompaniaSeguro(o_TGENM_COMPANIA_SEGUROS);
        }

        public Dictionary<string, object> prd_actualiza_CompaniaSeguro(T_GENM_COMPANIA_SEGUROS o_TGENM_COMPANIA_SEGUROS)
        {
            return new T_GENM_COMPANIA_SEGUROS_DA().prd_actualiza_CompaniaSeguro(o_TGENM_COMPANIA_SEGUROS);
        }

    }
}
