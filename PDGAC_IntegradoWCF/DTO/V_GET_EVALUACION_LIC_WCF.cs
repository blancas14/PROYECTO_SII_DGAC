using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_EVALUACION_LIC_WCF
    {
        [DataMember]
        public string XID_EVALUACION_LIC { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        public string DES_TIPO_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string XFECHA_PRORROGA { get; set; }
    }
}