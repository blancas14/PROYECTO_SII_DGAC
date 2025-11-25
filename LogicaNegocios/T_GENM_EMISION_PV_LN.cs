using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EMISION_PV_LN
    {
        public Dictionary<string, object> PRD_INSERT_EMISION_PV(T_GENM_EMISION_PV o_TGENM_EMISION_PV)
        {
            return new T_GENM_EMISION_PV_DA().PRD_INSERT_EMISION_PV(o_TGENM_EMISION_PV);
        }
        public Dictionary<string, object> PRD_REMOVE_EMISION_PV(T_GENM_EMISION_PV o_TGENM_EMISION_PV)
        {
            return new T_GENM_EMISION_PV_DA().PRD_REMOVE_EMISION_PV(o_TGENM_EMISION_PV);
        }
    }
}
