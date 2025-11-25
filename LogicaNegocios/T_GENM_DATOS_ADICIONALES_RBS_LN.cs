using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_ADICIONALES_RBS_LN
    {
        public T_GENM_DATOS_ADICIONALES_RBS prd_get_datos_adicional_rbs(string Id_Vigilancia_RBS)
        {
            return new T_GENM_DATOS_ADICIONALES_RBS_DA().prd_get_datos_adicional_rbs(Id_Vigilancia_RBS);
        }
        public Dictionary<string, object> prd_inserta_data_adicional_rbs(T_GENM_DATOS_ADICIONALES_RBS o_Data)
        { 
            return new T_GENM_DATOS_ADICIONALES_RBS_DA().prd_inserta_data_adicional_rbs(o_Data);
        }

    }
}
