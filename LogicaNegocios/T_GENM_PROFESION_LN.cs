using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROFESION_LN
    {
        public List<T_GENM_PROFESION> PRD_PAG_PROFESION_CONTRATO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PROFESION_DA().PRD_PAG_PROFESION_CONTRATO(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_PROFESION PRD_DET_TIPO_PROFESION(T_GENM_PROFESION o_GENM_PROFESION)
        {
            return new T_GENM_PROFESION_DA().PRD_DET_TIPO_PROFESION(o_GENM_PROFESION);
        }
        public Dictionary<string, object> PRD_INSERT_PROFESION(T_GENM_PROFESION o_TGENM_PROFESION)
        {
            return new T_GENM_PROFESION_DA().PRD_INSERT_PROFESION(o_TGENM_PROFESION);
        }
        public Dictionary<string, object> PRD_UPDATE_PROFESION(T_GENM_PROFESION o_GENM_PROFESION)
        {
            return new T_GENM_PROFESION_DA().PRD_UPDATE_PROFESION(o_GENM_PROFESION);
        }
    }
}
