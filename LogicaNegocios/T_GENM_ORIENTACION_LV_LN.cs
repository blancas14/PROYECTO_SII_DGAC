using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ORIENTACION_LV_LN
    {
        public List<T_GENM_ORIENTACION_LV> prd_get_orientacion(string Index)
        {
            return new T_GENM_ORIENTACION_LV_DA().prd_get_orientacion(Index);
        }
        public Dictionary<string, object> prd_inserta_orientacion(T_GENM_ORIENTACION_LV o_T_GENM_ORIENTACION_LV)
        {
            return new T_GENM_ORIENTACION_LV_DA().prd_inserta_orientacion(o_T_GENM_ORIENTACION_LV);
        }
    }
}
