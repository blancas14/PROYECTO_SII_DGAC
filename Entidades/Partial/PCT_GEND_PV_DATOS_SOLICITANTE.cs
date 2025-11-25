using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_DATOS_SOLICITANTE
    {
        public T_GEND_PV_DATOS_SOLICITANTE() { }
        [DataMember]
        public string XID_PV_DATOS_SOLICITANTE { get; set; }
        [DataMember]
        public string XID_SOL_PERMIS_INTERNACI_PV { get; set; }
    }
}