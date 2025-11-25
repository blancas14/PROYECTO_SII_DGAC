using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TIPO_CUENTA_LN
    {
        public List<T_GENM_TIPO_CUENTA> PRD_PAG_TIPO_CUENTA_BANCO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_CUENTA_DA().PRD_PAG_TIPO_CUENTA_BANCO(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_TIPO_CUENTA PRD_DET_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_GENM_TIPO_CUENTA)
        {
            return new T_GENM_TIPO_CUENTA_DA().PRD_DET_TIPO_CUENTA(o_GENM_TIPO_CUENTA);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_TGENM_TIPO_CUENTA)
        {
            return new T_GENM_TIPO_CUENTA_DA().PRD_INSERT_TIPO_CUENTA(o_TGENM_TIPO_CUENTA);
        }
        public Dictionary<string, object> PRD_UPDATE_TIPO_CUENTA(T_GENM_TIPO_CUENTA o_TGENM_TIPO_CUENTA)
        {
            return new T_GENM_TIPO_CUENTA_DA().PRD_UPDATE_TIPO_CUENTA(o_TGENM_TIPO_CUENTA);
        }
    }
}
