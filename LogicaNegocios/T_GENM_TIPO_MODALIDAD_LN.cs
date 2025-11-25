using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TIPO_MODALIDAD_LN
    {
        public List<T_GENM_TIPO_MODALIDAD> PRD_SEL_PAG_TIPO_MODALIDAD(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_MODALIDAD_DA().PRD_SEL_PAG_TIPO_MODALIDAD(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_TIPO_MODALIDAD PRD_DET_TIPO_MODALIDAD(T_GENM_TIPO_MODALIDAD o_GENM_TIPO_MODALIDAD)
        {
            return new T_GENM_TIPO_MODALIDAD_DA().PRD_DET_TIPO_MODALIDAD(o_GENM_TIPO_MODALIDAD);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_MODALIDAD(T_GENM_TIPO_MODALIDAD o_TGENM_TIPO_MODALIDAD)
        {
            return new T_GENM_TIPO_MODALIDAD_DA().PRD_INSERT_TIPO_MODALIDAD(o_TGENM_TIPO_MODALIDAD);
        }
        public Dictionary<string, object> PRD_UPDATE_TIPO_MODALIDAD(T_GENM_TIPO_MODALIDAD o_TENM_TIPO_MODALIDAD)
        {
            return new T_GENM_TIPO_MODALIDAD_DA().PRD_UPDATE_TIPO_MODALIDAD(o_TENM_TIPO_MODALIDAD);
        }
    }
}
