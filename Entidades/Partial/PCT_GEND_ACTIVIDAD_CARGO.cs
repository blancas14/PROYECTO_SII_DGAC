using Entidades.Helpers;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_ACTIVIDAD_CARGO
    {
        [DataMember]
        [Encryption("ID_ACTIVIDAD_CARGO")]
        public string XID_ACTIVIDAD_CARGO { get; set; }

        [DataMember]
        public string XID_CARGO_DGAC { get; set; }
    }
}
