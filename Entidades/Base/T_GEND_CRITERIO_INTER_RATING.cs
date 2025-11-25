using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_CRITERIO_INTER_RATING
    {
        [DataMember]
        public int ID_CRITERIO_INTER_RATING { get; set; }

        [DataMember]
        public int ID_DIM_INTER_RATING { get; set; }

        [DataMember]
        public int ID_CRITERIO_EVALUACION_PVE { get; set; }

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
