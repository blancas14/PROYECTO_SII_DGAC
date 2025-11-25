using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_VINCULO_LABORAL_PJ_PA_WCF
    {
        [DataMember]
        public string XID_VINCULO_LABORAL_PJ_PA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_TERMINO { get; set; }

        [DataMember]
        public bool FLG_CONTRATO_INDETERMINADO { get; set; }
    }
}