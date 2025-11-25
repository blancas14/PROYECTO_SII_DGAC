using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Entidades.Base
{
    public class T_GEND_OPCION_PARTE_PREGUNTA
    {
        [XmlElement("ID_OPCION_PARTE_PREGUNTA")]
        public int ID_OPCION_PARTE_PREGUNTA { get; set; }

        [XmlElement("DESCRIPCION")]
        public string DESCRIPCION { get; set; }

        [XmlElement("FLG_RPTA_CORRECTA")]
        public bool FLG_RPTA_CORRECTA { get; set; }
    }
}
