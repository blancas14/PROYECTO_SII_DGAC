using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TIPO_COMISION_SEGURO_LN
    {
        public List<T_GENM_TIPO_COMISION_SEGURO> PRD_PAG_TIPO_COMISION_SEGURO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_COMISION_SEGURO_DA().PRD_PAG_TIPO_COMISION_SEGURO(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_TIPO_COMISION_SEGURO PRD_DET_TIPO_COMISION(T_GENM_TIPO_COMISION_SEGURO o_GENM_TIPO_COMISION_SEGURO)
        {
            return new T_GENM_TIPO_COMISION_SEGURO_DA().PRD_DET_TIPO_COMISION(o_GENM_TIPO_COMISION_SEGURO);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_COMISION(T_GENM_TIPO_COMISION_SEGURO o_TGENM_TIPO_COMISION_SEGURO)
        {
            return new T_GENM_TIPO_COMISION_SEGURO_DA().PRD_INSERT_TIPO_COMISION(o_TGENM_TIPO_COMISION_SEGURO);
        }
        public Dictionary<string, object> PRD_UPDATE_TIPO_COMISION(T_GENM_TIPO_COMISION_SEGURO o_TGENM_TIPO_COMISION_SEGURO)
        {
            return new T_GENM_TIPO_COMISION_SEGURO_DA().PRD_UPDATE_TIPO_COMISION(o_TGENM_TIPO_COMISION_SEGURO);
        }
    }
}
