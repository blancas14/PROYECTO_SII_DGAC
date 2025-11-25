using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NOTIF_SOL_RPAS
    {
        public T_GENM_NOTIF_SOL_RPAS() { }

        [DataMember]
        public string XID_NOTIF_SOL_RPAS { get; set; }
        [DataMember]
        public string XCONT_SOLICITUD { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS_INI { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS_FIN { get; set; }
        [DataMember]
        public string XID_HESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XID_ESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string STR_FEC_NOTIFICA { get; set; }
        [DataMember]
        public bool FLG_ADJUNTO_INF { get; set; }
        [DataMember]
        public string NOM_INFORME { get; set; }
        [DataMember]
        public string NOM_FILE_INFORME { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XID_ESTADO_SOLICITUD { get; set; }
    }
}
