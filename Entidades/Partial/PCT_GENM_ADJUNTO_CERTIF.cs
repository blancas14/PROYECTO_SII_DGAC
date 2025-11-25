using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ADJUNTO_CERTIF
    {
        public T_GENM_ADJUNTO_CERTIF() { }

        [DataMember]
        public string XID_ADJUNTO_CERTIF { get; set; }

        [DataMember]
        public string XID_RESPUESTA_REUNION { get; set; }

        [DataMember]
        public string XID_CERTIF_REUNION { get; set; }

        [DataMember]
        public string DESC_TRAMITE { get; set; }

        [DataMember]
        public string STR__FEC_OFICIO { get; set; }

        [DataMember]
        public string RESUMEN_RESPUESTA { get; set; }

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
        public bool TIENE_RESPUESTA { get; set; }
    }
}
