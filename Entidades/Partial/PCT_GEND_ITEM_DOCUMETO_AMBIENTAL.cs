using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ITEM_DOCUMETO_AMBIENTAL
    {
        public T_GEND_ITEM_DOCUMETO_AMBIENTAL()
        {
        }

        [DataMember]
        public string XID_ITEM_DOCUMETO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_DOCUMENTO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_CONTENIDO_FORMATO { get; set; }
        
        [DataMember]
        public string XID_TIPO_IMPACTO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_GRADO_AMBIENTAL { get; set; }
    }
}
