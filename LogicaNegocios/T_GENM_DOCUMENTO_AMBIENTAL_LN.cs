using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_DOCUMENTO_AMBIENTAL_LN
    {
        public T_GENM_DOCUMENTO_AMBIENTAL prd_get_datos_doc_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental)
        {
            return new T_GENM_DOCUMENTO_AMBIENTAL_DA().prd_get_datos_doc_ambiental(o_DocumentoAmbiental);
        }
        public Dictionary<string, object> prd_insertar_docu_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental, XElement xEleInformacion, XElement xEleContenido)
        {
            return new T_GENM_DOCUMENTO_AMBIENTAL_DA().prd_insertar_docu_ambiental(o_DocumentoAmbiental, xEleInformacion, xEleContenido);
        }
        public Dictionary<string, object> prd_actualiza_docu_ambiental(T_GENM_DOCUMENTO_AMBIENTAL o_DocumentoAmbiental, XElement xEleInformacion, XElement xEleContenido)
        {
            return new T_GENM_DOCUMENTO_AMBIENTAL_DA().prd_actualiza_docu_ambiental(o_DocumentoAmbiental, xEleInformacion, xEleContenido);
        }
        public List<T_GENM_DOCUMENTO_AMBIENTAL> prd_bandeja_formato(int Id_Persona_Juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DOCUMENTO_AMBIENTAL_DA().prd_bandeja_formato(Id_Persona_Juridica, NumPag, CantRegxPag);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_ambiental()
        {
            return new T_GENM_DOCUMENTO_AMBIENTAL_DA().prd_listar_empresa_ambiental();
        }
    }
}
