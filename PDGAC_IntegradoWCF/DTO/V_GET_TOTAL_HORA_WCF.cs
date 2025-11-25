using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_TOTAL_HORA_WCF
    {
        [DataMember]
        public string XID_TIPO_TRIPULACION { get; set; }

        [DataMember]
        public string DESC_TIPO_TRIPULACION { get; set; }

        [DataMember]
        public string HORAS { get; set; }

        [DataMember]
        public string IFR { get; set; }

        [DataMember]
        public string DIURNO { get; set; }

        [DataMember]
        public string NOCTURNO { get; set; }

        [DataMember]
        public string INSTRUCTOR { get; set; }

        [DataMember]
        public string INTERNAC { get; set; }

        [DataMember]
        public string REFORZADA { get; set; }

        [DataMember]
        public string H_MAS_R { get; set; }

        [DataMember]
        public string FUNCION { get; set; }
    }
}