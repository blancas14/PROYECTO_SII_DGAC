using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CODIGO_PELIGRO_RBS_LN
    {
        public T_GENM_CODIGO_PELIGRO_RBS prd_detalle_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            return new T_GENM_CODIGO_PELIGRO_RBS_DA().prd_detalle_peligro_rbs(o_Codigo_Peligro);
        }
        public Dictionary<string, object> prd_inserta_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            return new T_GENM_CODIGO_PELIGRO_RBS_DA().prd_inserta_peligro_rbs(o_Codigo_Peligro);
        }
        public Dictionary<string, object> prd_update_peligro_rbs(T_GENM_CODIGO_PELIGRO_RBS o_Codigo_Peligro)
        {
            return new T_GENM_CODIGO_PELIGRO_RBS_DA().prd_update_peligro_rbs(o_Codigo_Peligro);
        }
    }
}
