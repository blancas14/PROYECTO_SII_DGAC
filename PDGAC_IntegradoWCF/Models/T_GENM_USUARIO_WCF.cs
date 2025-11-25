using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    public class T_GENM_USUARIO_WCF
    {
        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string USUARIO { get; set; }

        [DataMember]
        public string PASSWORD { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}