using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GENM_PAIS_WCF
    {
        [DataMember]
        public string XID_PAIS { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
