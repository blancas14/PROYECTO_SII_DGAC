using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GENM_USUARIO_PA_WCF
    {
        [DataMember]
        public string XID_USUARIO_PA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }
    }
}