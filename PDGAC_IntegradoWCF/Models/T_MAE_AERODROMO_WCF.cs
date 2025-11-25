using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_AERODROMO_WCF
    {
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string OACI { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
