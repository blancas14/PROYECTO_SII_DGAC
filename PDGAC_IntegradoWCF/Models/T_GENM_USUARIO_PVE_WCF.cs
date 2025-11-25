using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GENM_USUARIO_PVE_WCF
    {
        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}