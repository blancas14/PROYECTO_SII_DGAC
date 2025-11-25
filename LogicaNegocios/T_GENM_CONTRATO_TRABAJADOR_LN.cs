using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONTRATO_TRABAJADOR_LN
    {
        public List<T_GENM_CONTRATO_TRABAJADOR> PRD_SELECT_CONTRATOS(string XID_TRABAJADOR)
        {
            return new T_GENM_CONTRATO_TRABAJADOR_DA().PRD_SELECT_CONTRATOS(XID_TRABAJADOR);
        }
        public T_GENM_CONTRATO_TRABAJADOR PRD_MSELEC_CESE(T_GENM_TRABAJADOR O_T_GENM_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_MSELEC_CESE(O_T_GENM_TRABAJADOR);
        }
    }
}
