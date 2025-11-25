using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_FILE_EMISION_PERMISO
    {
        public T_GEND_PV_FILE_EMISION_PERMISO() { }
        [DataMember]
        public string XID_PV_FILE_EMISION_PERMISO { get; set; }
        [DataMember]
        public string XID_EMISION_PERMIS_VUELO_PV { get; set; }
    }
}
