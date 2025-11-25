using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INVESTIGADOR_CIAA_LN
    {
        public List<T_GENM_INVESTIGADOR_CIAA> prd_search_investigador_ciaa(string NOMBRE_COMPLETO, int NumPag, int CantRegxPag)
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_search_investigador_ciaa(NOMBRE_COMPLETO, NumPag, CantRegxPag);
        }

        public List<T_GENM_INVESTIGADOR_CIAA> prd_select_investigador_ciaa()
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_select_investigador_ciaa();
        }

        public T_GENM_INVESTIGADOR_CIAA prd_get_investigador_ciaa(string XID_INVESTIGADOR_CIAA)
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_get_investigador_ciaa(XID_INVESTIGADOR_CIAA);
        }

        public Dictionary<string, object> prd_insert_investigador_ciaa(T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa)
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_insert_investigador_ciaa(oGenmInvestigadorCiaa);
        }

        public Dictionary<string, object> prd_update_investigador_ciaa(T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa)
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_update_investigador_ciaa(oGenmInvestigadorCiaa);
        }

        public List<T_GENM_TRABAJADOR> prd_select_trabajador()
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_select_trabajador();
        }

        public T_GENM_TRABAJADOR prd_get_trabajador(string XID_TRABAJADOR)
        {
            return new T_GENM_INVESTIGADOR_CIAA_DA().prd_get_trabajador(XID_TRABAJADOR);
        }
    }
}
