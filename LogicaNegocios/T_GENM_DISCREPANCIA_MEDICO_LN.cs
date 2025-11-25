using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DISCREPANCIA_MEDICO_LN
    {
        public List<T_GENM_DISCREPANCIA_MEDICO> prd_detalle_Discrepancias(string inspeccion)
        {
            return new T_GENM_DISCREPANCIA_MEDICO_DA().prd_detalle_Discrepancias(inspeccion);
        }
        public Dictionary<string, object> prd_inserta_discrepancia(T_GENM_DISCREPANCIA_MEDICO oDiscrepancia)
        {
            return new T_GENM_DISCREPANCIA_MEDICO_DA().prd_inserta_discrepancia(oDiscrepancia);
        }
        public Dictionary<string, object> prd_actualiza_discrepancia(T_GENM_DISCREPANCIA_MEDICO oDiscrepancia)
        {
            return new T_GENM_DISCREPANCIA_MEDICO_DA().prd_actualiza_discrepancia(oDiscrepancia);
        }
        public T_GENM_DISCREPANCIA_MEDICO prd_det_discr_sel(string Index)
        {
            return new T_GENM_DISCREPANCIA_MEDICO_DA().prd_det_discr_sel(Index);
        }
        public Dictionary<string, object> prd_actual_estado_discrepancia(T_GENM_DISCREPANCIA_MEDICO o_Genm_Discrepancia)
        {
            return new T_GENM_DISCREPANCIA_MEDICO_DA().prd_actual_estado_discrepancia(o_Genm_Discrepancia);
        }

    }
}
