using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONDICION_LABORAL_LN
    {
        public List<T_GENM_CONDICION_LABORAL> PRD_PAG_CONDICION_CONTRATO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CONDICION_LABORAL_DA().PRD_PAG_CONDICION_CONTRATO(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_CONDICION_LABORAL PRD_DET_CONDICION(T_GENM_CONDICION_LABORAL o_GENM_CONDICION_LABORAL)
        {
            return new T_GENM_CONDICION_LABORAL_DA().PRD_DET_CONDICION(o_GENM_CONDICION_LABORAL);
        }
        public Dictionary<string, object> PRD_INSERT_CONDICION(T_GENM_CONDICION_LABORAL o_TGENM_CONDICION_LABORAL)
        {
            return new T_GENM_CONDICION_LABORAL_DA().PRD_INSERT_CONDICION(o_TGENM_CONDICION_LABORAL);
        }
        public Dictionary<string, object> PRD_UPDATE_CONDICION(T_GENM_CONDICION_LABORAL o_TGENM_CONDICION_LABORAL)
        {
            return new T_GENM_CONDICION_LABORAL_DA().PRD_UPDATE_CONDICION(o_TGENM_CONDICION_LABORAL);
        }

    }
}
