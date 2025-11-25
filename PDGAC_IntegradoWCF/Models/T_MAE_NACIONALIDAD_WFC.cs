using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_MAE_NACIONALIDAD_WCF
    {
        [DataMember]
        public string XID_NACIONALIDAD { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
