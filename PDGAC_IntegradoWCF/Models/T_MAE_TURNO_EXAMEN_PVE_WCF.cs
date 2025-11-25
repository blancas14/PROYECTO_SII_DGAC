using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    public class T_MAE_TURNO_EXAMEN_PVE_WCF
    {
        [DataMember]
        public string XID_TURNO_EXAMEN_PVE { get; set; }
        [DataMember]
        public string HORA_INICIAL { get; set; }
        [DataMember]
        public int CAPACIDAD { get; set; }
    }
}