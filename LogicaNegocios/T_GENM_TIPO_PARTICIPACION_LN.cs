using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TIPO_PARTICIPACION_LN
    {
        public List<T_GENM_TIPO_PARTICIPACION> PRD_SEL_PAG_TIPO_PARTICIPACION(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_PARTICIPACION_DA().PRD_SEL_PAG_TIPO_PARTICIPACION(descripcion,NumPag, CantRegxPag);
        }
        public T_GENM_TIPO_PARTICIPACION PRD_DET_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_GENM_TIPO_PARTICIPACION)
        {
            return new T_GENM_TIPO_PARTICIPACION_DA().PRD_DET_TIPO_PARTICIPA(o_GENM_TIPO_PARTICIPACION);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_TGENM_TIPO_PARTICIPACION)
        {
            return new T_GENM_TIPO_PARTICIPACION_DA().PRD_INSERT_TIPO_PARTICIPA(o_TGENM_TIPO_PARTICIPACION);
        }
        public Dictionary<string, object> PRD_UPDATE_TIPO_PARTICIPA(T_GENM_TIPO_PARTICIPACION o_TGENM_TIPO_PARTICIPACION)
        {
            return new T_GENM_TIPO_PARTICIPACION_DA().PRD_UPDATE_TIPO_PARTICIPA(o_TGENM_TIPO_PARTICIPACION);
        }
    }
}
