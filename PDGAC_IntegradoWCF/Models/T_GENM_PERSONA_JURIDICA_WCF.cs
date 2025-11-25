using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GENM_PERSONA_JURIDICA_WCF
    {
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string RAZON_SOCIAL { get; set; }
    }
}