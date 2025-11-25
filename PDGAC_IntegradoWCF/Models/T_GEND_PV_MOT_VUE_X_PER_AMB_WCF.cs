using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GEND_PV_MOT_VUE_X_PER_AMB_WCF
    {
        [DataMember]
        public string XID_PV_MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        public string XID_TIPO_AMBITO { get; set; }
        [DataMember]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public string XID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public string XID_PV_MOTIVO_VUELO { get; set; }
        [DataMember]
        public string DESC_ESP { get; set; }
        [DataMember]
        public string DESC_ENG { get; set; }
    }
}