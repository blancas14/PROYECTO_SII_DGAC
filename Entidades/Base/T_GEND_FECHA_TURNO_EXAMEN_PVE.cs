using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_FECHA_TURNO_EXAMEN_PVE : BEEventPve
    {
        [DataMember]
        public int ID_FECHA_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public DateTime FECHA_EVALUACION { get; set; }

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
