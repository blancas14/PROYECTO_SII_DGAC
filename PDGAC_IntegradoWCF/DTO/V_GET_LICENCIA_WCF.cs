using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_LICENCIA_WCF
    {
        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public bool FLG_SUSPENCION { get; set; }

        [DataMember]
        public bool FLG_ACU_HORA { get; set; }

        [DataMember]
        public bool FLG_HISTORICO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }
    }
}