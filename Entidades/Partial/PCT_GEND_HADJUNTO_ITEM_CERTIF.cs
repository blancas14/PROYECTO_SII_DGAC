using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HADJUNTO_ITEM_CERTIF
    {
        public T_GEND_HADJUNTO_ITEM_CERTIF() { }

        [DataMember]
        public string XID_HADJUNTO_ITEM { get; set; }

        [DataMember]
        public string XID_HDESIGNACION_RESPUESTA { get; set; }

        [DataMember]
        public string XID_FASE_CERTIFICACION { get; set; }

        [DataMember]
        public string ORDEN { get; set; }

        [DataMember]
        public string XID_ORDEN { get; set; }

        [DataMember]
        public string NRO_CERTIFICADO { get; set; }

        [DataMember]
        public string FASE_CERTIFICACION_ACTUAL { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
