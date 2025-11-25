using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DOC_DISC_MEDICO_LN
    {
        public Dictionary<string, object> prd_inserta_doc_discrepancia(T_GENM_DOC_DISC_MEDICO o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOC_DISC_MEDICO_DA().prd_inserta_doc_discrepancia(o_TGENM_DOCUMENTO_DISCREPANCIA);
        }
    }
}
