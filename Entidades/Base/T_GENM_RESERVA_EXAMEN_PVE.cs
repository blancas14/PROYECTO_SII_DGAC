using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_RESERVA_EXAMEN_PVE : BEEventPve
    {
        [DataMember]
        public int ID_RESERVA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public int ID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_EVALUACION_PVE { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_ESTADO_TRAMITE_PVE { get; set; }

        [DataMember]
        public int ID_TRAMITE_TUPA { get; set; }

        [DataMember]
        public string COD_RESERVA_EXAMEN { get; set; }

        [DataMember]
        public string NRO_EXPEDIENTE { get; set; }

        [DataMember]
        public DateTime FECHA_EVALUACION { get; set; }

        [DataMember]
        public string COMENTARIO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
