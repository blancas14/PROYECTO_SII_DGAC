using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERSONA_PARENTESCO_LN
    {
        public List<T_GENM_PERSONA_PARENTESCO> PRD_PAGINA_FAMILIAR_PN(string XID_PERSONA_NATURAL, string XID_TRABAJADOR)
        {
            return new T_GENM_PERSONA_PARENTESCO_DA().PRD_PAGINA_FAMILIAR_PN(XID_PERSONA_NATURAL, XID_TRABAJADOR);
        }
        public T_GENM_PERSONA_NATURAL PRD_MSELECT_FAMILIAR_PN(string XID_PERSONA_PARENTESCO)
        {
            return new T_GENM_PERSONA_PARENTESCO_DA().PRD_MSELECT_FAMILIAR_PN(XID_PERSONA_PARENTESCO);
        }

    }
}
