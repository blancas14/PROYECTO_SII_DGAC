using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_DATOS_FACTURACION
    {
        public T_GEND_PV_DATOS_FACTURACION() { }
        [DataMember]
        public string XID_PV_DATOS_FACTURACION { get; set; }
        [DataMember]
        public string XID_SOL_PERMIS_INTERNACI_PV { get; set; }
    }
}