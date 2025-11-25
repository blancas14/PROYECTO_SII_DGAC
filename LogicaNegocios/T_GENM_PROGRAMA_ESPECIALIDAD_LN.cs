using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROGRAMA_ESPECIALIDAD_LN
    {
        public Dictionary<string, object> PRD_INSERT_PROG_ESPEC(T_GENM_PROGRAMA_ESPECIALIDAD o_TGENM_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GENM_PROGRAMA_ESPECIALIDAD_DA().PRD_INSERT_PROG_ESPEC(o_TGENM_PROGRAMA_ESPECIALIDAD);
        }
        public Dictionary<string, object> PRD_UPDATE_PROG_ESPC(T_GENM_PROGRAMA_ESPECIALIDAD o_TGENM_PROGRAMA_ESPECIALIDAD)
        {
            return new T_GENM_PROGRAMA_ESPECIALIDAD_DA().PRD_UPDATE_PROG_ESPC(o_TGENM_PROGRAMA_ESPECIALIDAD);
        }
        public T_GENM_PROGRAMA_ESPECIALIDAD PRD_MSELECT_PROG_ESPECD(string XID_DIRECCION_COORDINACION)
        {
            return new T_GENM_PROGRAMA_ESPECIALIDAD_DA().PRD_MSELECT_PROG_ESPECD(XID_DIRECCION_COORDINACION);
        }

    }
}
