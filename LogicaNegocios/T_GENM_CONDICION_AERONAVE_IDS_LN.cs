using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONDICION_AERONAVE_IDS_LN
    {
        public List<T_GENM_CONDICION_AERONAVE_IDS> prd_lista_condicion_ids()
        {
            return new T_GENM_CONDICION_AERONAVE_IDS_DA().prd_lista_condicion_ids();
        }
        public Dictionary<string, object> prd_inserta_condicion_aer_ids(T_GENM_CONDICION_AERONAVE_IDS o_T_GENM_CONDICION_AERONAVE_IDS)
        {
            return new T_GENM_CONDICION_AERONAVE_IDS_DA().prd_inserta_condicion_aer_ids(o_T_GENM_CONDICION_AERONAVE_IDS);
        }
        public Dictionary<string, object> prd_update_condicion_aer_ids(T_GENM_CONDICION_AERONAVE_IDS o_T_GENM_CONDICION_AERONAVE_IDS)
        {
            return new T_GENM_CONDICION_AERONAVE_IDS_DA().prd_update_condicion_aer_ids(o_T_GENM_CONDICION_AERONAVE_IDS);
        }
        public List<T_GENM_CONDICION_AERONAVE_IDS> prd_lista_condicion_aer_ids(string Index)
        {
            return new T_GENM_CONDICION_AERONAVE_IDS_DA().prd_lista_condicion_aer_ids(Index);
        }

    }
}
