using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_PREVALIDAR_TRIPU_WCF
    {
        [DataMember]
        public string XID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public string XID_PAIS_EMISION { get; set; }
        [DataMember]
        public string PAIS_EMISION { get; set; }
        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        public string TIPO_LICENCIA_ESP { get; set; }
        [DataMember]
        public string TIPO_LICENCIA_ENG { get; set; }
        [DataMember]
        public string NUMERO_LICENCIA { get; set; }
        [DataMember]
        public string NOMBRE { get; set; }
        [DataMember]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        public string APELLIDO_MATERNO { get; set; }
        [DataMember]
        public string VENCIMIENTO_GENERAL { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
    }
}