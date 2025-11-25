using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_MAE_TIPO_LICENCIA_WCF
    {
        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        public string DESCRIPCION_ESPANOL { get; set; }
        [DataMember]
        public string DESCRIPCION_INGLES { get; set; }
    }
}