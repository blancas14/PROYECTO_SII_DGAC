using System.Collections.Generic;
using System.Xml.Serialization;

namespace Entidades.Base
{
    [XmlRoot("ArrayOfT_GEND_OPCION_PARTE_PREGUNTA")]
    public class BEXmlOption
    {
        public BEXmlOption()
        {
            List_Opcion_Parte_Pregunta = new List<T_GEND_OPCION_PARTE_PREGUNTA>();
        }

        [XmlElement("T_GEND_OPCION_PARTE_PREGUNTA")]
        public List<T_GEND_OPCION_PARTE_PREGUNTA> List_Opcion_Parte_Pregunta { get; set; }
    }
}
