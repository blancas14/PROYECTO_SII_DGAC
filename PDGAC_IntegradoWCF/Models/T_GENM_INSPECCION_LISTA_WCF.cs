using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GENM_INSPECCION_LISTA_WCF
    {
        [DataMember]
        public int XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public int XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }
    }
}