using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_MON_EXAM_TEORICO_RPAS
    {
        [DataMember]
        public string XID_MON_EXAM_TEORICO_RPAS { get; set; }

        [DataMember]
        public string XID_EXAMEN_TEORICO_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_EVENTO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string XFEC_REG { get; set; }
    }
}
