using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_TEMA_RPAS_PVE
    {
        [DataMember]
        public string XID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public int CNT_PREGUNTA_RPAS_PVE { get; set; }
    }
}
