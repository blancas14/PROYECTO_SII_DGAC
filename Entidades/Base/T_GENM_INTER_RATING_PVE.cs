using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_INTER_RATING_PVE
    {
        [DataMember]
        public int ID_INTER_RATING_PVE { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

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
