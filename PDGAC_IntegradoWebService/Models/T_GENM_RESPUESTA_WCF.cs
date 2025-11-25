using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWebService.Models
{
    [DataContract]
    public class T_GENM_RESPUESTA_WCF
    {
        [DataMember]
        public string FLAG { get; set; }

        [DataMember]
        public string MENSAJE { get; set; }

    }
}