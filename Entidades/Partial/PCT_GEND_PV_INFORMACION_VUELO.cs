using Entidades.Helpers;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_INFORMACION_VUELO
    {
        public T_GEND_PV_INFORMACION_VUELO() { }
        [DataMember]
        [Encryption("ID_PV_INFORMACION_VUELO")]
        public string XID_PV_INFORMACION_VUELO { get; set; }
        [DataMember]
        [Encryption("ID_PV_SOLICITUD_PERMISO")]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
    }
}