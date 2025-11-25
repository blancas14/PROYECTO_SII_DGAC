using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_VENCERT_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_VENCERT_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_DATOS_INSPECCION_PA { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public DateTime FECHA_CERT_VENC { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public DateTime FECHA_NOTIF { get; set; }

        [DataMember]
        public DateTime FEC_PROCESO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public int ID_DATOS_INSPECCION_PA_NEW { get; set; }

        public string id { get; set; }
        public string title { get; set; }
        public string start { get; set; }
        public string color { get; set; }
        public string description { get; set; }
        public string end { get; set; }
        public string data_toogle { get; set; }
    }
}
