using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SUCESO_AERONAVE_IDS_LN
    {
        public Dictionary<string, object> prd_inserta_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            return new T_GENM_SUCESO_AERONAVE_IDS_DA().prd_inserta_suceso_ids(o_T_GENM_SUCESO_AERONAVE_IDS);
        }
        public Dictionary<string, object> prd_update_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            return new T_GENM_SUCESO_AERONAVE_IDS_DA().prd_update_suceso_ids(o_T_GENM_SUCESO_AERONAVE_IDS);
        }
        public Dictionary<string, object> prd_inserta_archivo_suceso_ids(T_GENM_SUCESO_AERONAVE_IDS o_T_GENM_SUCESO_AERONAVE_IDS)
        {
            return new T_GENM_SUCESO_AERONAVE_IDS_DA().prd_inserta_archivo_suceso_ids(o_T_GENM_SUCESO_AERONAVE_IDS);
        }
    }
}
