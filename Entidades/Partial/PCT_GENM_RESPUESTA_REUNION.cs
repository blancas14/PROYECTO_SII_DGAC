using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESPUESTA_REUNION
    {
        public T_GENM_RESPUESTA_REUNION() { }

        [DataMember]
        public string XID_RESPUESTA_REUNION { get; set; }

        [DataMember]
        public string XID_DESIGNACION_REUNION { get; set; }

        [DataMember]
        public string XID_ESTADO_RESPUESTA { get; set; }

        [DataMember]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_ESTADO_RESPUESTA_REUNION { get; set; }

        [DataMember]
        public string ORDEN { get; set; }

        [DataMember]
        public string XID_ORDEN { get; set; }
        [DataMember]
        public string NRO_CERTIFICADO { get; set; }
    }
}
