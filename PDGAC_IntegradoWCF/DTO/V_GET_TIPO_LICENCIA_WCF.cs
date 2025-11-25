using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_TIPO_LICENCIA_WCF
    {
        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }
    }
}