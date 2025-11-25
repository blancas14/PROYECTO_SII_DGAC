using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_MON_EXAM_TEORICO_RPAS
    {
        [DataMember]
        public int ID_MON_EXAM_TEORICO_RPAS { get; set; }

        [DataMember]
        public int ID_EXAMEN_TEORICO_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_EVENTO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DIRECCION_IP { get; set; }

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
