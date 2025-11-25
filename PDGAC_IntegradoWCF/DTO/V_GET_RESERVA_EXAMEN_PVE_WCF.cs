using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_GET_RESERVA_EXAMEN_PVE_WCF
    {
        [DataMember]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string XID_EVALUACION_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_ESTADO_TRAMITE_PVE { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string HORA_INICIAL { get; set; }

        [DataMember]
        public string DESC_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_EVALUACION_PVE { get; set; }

        [DataMember]
        public string DESC_ESTADO_TRAMITE_PVE { get; set; }
    }
}