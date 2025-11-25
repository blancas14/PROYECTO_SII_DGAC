using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRABAJADOR_EXPERIENCIA_LN
    {
        public Dictionary<string, object> PRD_INSERT_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_INSERT_EXPERIENCIA(o_Experiencia);
        }
        public Dictionary<string, object> PRD_UPDATE_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_UPDATE_EXPERIENCIA(o_Experiencia);
        }
        public List<T_GENM_TRABAJADOR_EXPERIENCIA> PRD_PAG_EXPERIENCIA(string XID_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_PAG_EXPERIENCIA(XID_TRABAJADOR);
        }
        public T_GENM_TRABAJADOR_EXPERIENCIA PRD_MSELEC_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_T_GENM_TRABAJADOR_EXPERIENCIA)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_MSELEC_EXPERIENCIA(o_T_GENM_TRABAJADOR_EXPERIENCIA);
        }
        public T_GENM_TR_FILE_EXPERIENCIA PRD_MSELECT_FILE_EXP(T_GENM_TR_FILE_EXPERIENCIA o_T_GENM_TR_FILE_EXPERIENCIA)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_MSELECT_FILE_EXP(o_T_GENM_TR_FILE_EXPERIENCIA);
        }
        public Dictionary<string, object> PRD_REMOVE_EXPERIENCIA_TR(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_REMOVE_EXPERIENCIA_TR(o_Experiencia);
        }

        public List<T_GENM_CONTRATO_TRABAJADOR> PRD_PAG_SERVICIO_DGAC(string XID_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_EXPERIENCIA_DA().PRD_PAG_SERVICIO_DGAC(XID_TRABAJADOR);
        }

    }
}
