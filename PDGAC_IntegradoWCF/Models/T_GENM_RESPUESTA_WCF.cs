using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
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