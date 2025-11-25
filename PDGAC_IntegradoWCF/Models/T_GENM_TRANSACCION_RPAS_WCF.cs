using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GENM_TRANSACCION_RPAS_WCF
    {
        [DataMember]
        public string ID_TRANSACCION_STD { get; set; }

        [DataMember]
        public string TOKEN { get; set; }
    }
}