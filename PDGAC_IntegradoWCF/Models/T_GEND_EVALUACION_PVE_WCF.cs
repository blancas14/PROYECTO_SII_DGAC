using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GEND_EVALUACION_PVE_WCF
    {
        [DataMember]
        public string XID_EVALUACION_PVE { get; set; }
        
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}