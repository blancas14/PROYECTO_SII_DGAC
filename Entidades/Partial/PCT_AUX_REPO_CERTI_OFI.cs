using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_AUX_REPO_CERTI_OFI
    {
        [DataMember]
        public string XID_REPO_CERTI_OF { get; set; }
        
        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_RAP_CERTI_OFI { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public bool FLG_DOWNLOAD { get; set; }
    }
}
