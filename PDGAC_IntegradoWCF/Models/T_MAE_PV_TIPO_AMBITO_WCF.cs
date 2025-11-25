using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_MAE_PV_TIPO_AMBITO_WCF
    {
        [DataMember]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_AMBITO { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
