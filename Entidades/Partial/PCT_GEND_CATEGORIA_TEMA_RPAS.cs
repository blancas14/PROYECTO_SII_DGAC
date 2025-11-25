using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_CATEGORIA_TEMA_RPAS
    {
        [DataMember]
        public string XID_CATEGORIA_TEMA_RPAS { get; set; }

        [DataMember]
        public string XID_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public string XID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_TEMA_RPAS_PVE { get; set; }
    }
}
