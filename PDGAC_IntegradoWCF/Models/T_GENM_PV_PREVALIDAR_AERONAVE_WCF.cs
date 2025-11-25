using System;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_PREVALIDAR_AERONAVE_WCF
    {
        [DataMember]
        public string XID_PV_PREVALIDAR_AERONAVE { get; set; }       
        [DataMember]
        public string FABRICANTE_PA { get; set; }
        [DataMember]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
        [DataMember]
        public string PESO_BASICO_VACIO { get; set; }
        [DataMember]
        public string VENCIMIENTO_GENERAL { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
    }
}