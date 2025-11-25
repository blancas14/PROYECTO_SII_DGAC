using Entidades.Helpers;
using PDGAC_IntegradoWCF.Filters;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GENM_RESERVA_EXAMEN_PVE_WCF
    {
        [DataMember]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_EVALUACION_PVE { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public int ID_TRAMITE_TUPA { get; set; }
    }
}