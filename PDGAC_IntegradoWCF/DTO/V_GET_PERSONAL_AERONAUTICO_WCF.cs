using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_PERSONAL_AERONAUTICO_WCF
    {
        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XFECHA_NACIMIENTO { get; set; }

        [DataMember]
        public string ID_TIPO_GENERO { get; set; }

        [DataMember]
        public string DESC_TIPO_GENERO { get; set; }

        [DataMember]
        public string ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string ARCHIVO_FIRMA { get; set; }

        [DataMember]
        public string FLG_ESTADO { get; set; }
    }
}