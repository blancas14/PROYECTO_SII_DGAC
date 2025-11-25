using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GENM_EVALUACION_LIC_WCF
    {
        [DataMember]
        public int XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        public int XID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public int XID_TIPO_EVALUACION_LIC { get; set; }
        [DataMember]
        public string FECHA_EVALUACION { get; set; }
    }
}