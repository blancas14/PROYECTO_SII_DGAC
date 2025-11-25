using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_MODELO_TIPO_AERONAVE_PA_WCF
    {
        [DataMember]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
