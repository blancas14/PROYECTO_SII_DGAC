using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_TURNO_EXAMEN_PVE
    {
        [DataMember]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string HORA_FINAL { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
