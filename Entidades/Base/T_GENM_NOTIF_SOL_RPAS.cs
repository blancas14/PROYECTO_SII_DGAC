using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_NOTIF_SOL_RPAS
    {
        [DataMember]
        public int ID_NOTIF_SOL_RPAS { get; set; }
        [DataMember]
        public int ID_USUARIO_NOTIFICA { get; set; }
        [DataMember]
        public DateTime FEC_NOTIFICA { get; set; }
        [DataMember]
        public int ID_SOLICITUD_RPAS_INI { get; set; }
        [DataMember]
        public int CONT_SOLICITUD { get; set; }
        [DataMember]
        public bool FLG_RESPUESTA { get; set; }
        [DataMember]
        public DateTime FEC_RESPUESTA { get; set; }
        [DataMember]
        public int ID_SOLICITUD_RPAS_FIN { get; set; }
        [DataMember]
        public string CORREO_PARA { get; set; }
        [DataMember]
        public string CORREO_CC { get; set; }
        [DataMember]
        public string ASUNTO_NOTIF { get; set; }
        [DataMember]
        public string DETALLE_NOTIF { get; set; }
        [DataMember]
        public bool FLG_ADJUNTO_NOTIF { get; set; }
        [DataMember]
        public bool FLG_ADJUNTO_OFICIO { get; set; }
        [DataMember]
        public int ID_HESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public int ID_ESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public string NEW_TOKEN { get; set; }
        [DataMember]
        public string COLOR { get; set; }
        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public bool FLG_ADJUNTO_RPAS_DIGITAL { get; set; }
    }
}
