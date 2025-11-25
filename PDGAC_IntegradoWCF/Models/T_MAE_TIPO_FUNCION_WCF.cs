using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_TIPO_FUNCION_WCF
    {
        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
