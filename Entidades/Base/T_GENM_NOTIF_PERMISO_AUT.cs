using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_NOTIF_PERMISO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_NOTIFICACION_PERMISO_AUT { get; set; }
        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }
        [DataMember]
        public int ID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        public string CORREO_PARA { get; set; }
        [DataMember]
        public string CORREO_CC { get; set; }
        [DataMember]
        public bool FILE_SOLICITUD_ADJUNTO { get; set; }

        [DataMember]
        public bool FLG_INCLUD_COMENTS { get; set; }
        [DataMember]
        public string ASUNTO { get; set; }
        [DataMember]
        public string MENSAJE { get; set; }
        [DataMember]
        public DateTime FEC_NOTIFICACION { get; set; }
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
        public bool FLG_AMHS { get; set; }
        [DataMember]
        public bool FLG_CONSTANCIA_PV { get; set; }

    }
}
